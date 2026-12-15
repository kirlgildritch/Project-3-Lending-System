<?php
require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

function escape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

function peso($value): string
{
    return '₱' . number_format((float) $value, 2);
}

try {
    $conn = getConnection();

    // Use posted payment totals, not installment allocations, to avoid double counting.
    // Resolve ownership against the current account link on every request.
    $stmt = $conn->prepare("
        SELECT p.PaymentId, p.LoanId, p.PaymentDate, p.PaymentAmount,
               p.PaymentMethod, p.ReferenceNumber, p.PrincipalPaid,
               p.InterestPaid, p.PenaltyPaid, p.ChargesPaid,
               SUM(p.PaymentAmount) OVER () AS TotalPayments,
               COUNT(*) OVER () AS PaymentCount
        FROM dbo.Payments p
        INNER JOIN dbo.Loans l ON l.LoanId = p.LoanId
        INNER JOIN dbo.BorrowerAccounts ba ON ba.CustomerId = l.CustomerId
        INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
        WHERE ba.BorrowerAccountId = ?
          AND ba.IsActive = 1
          AND ba.EmailVerifiedAt IS NOT NULL
          AND c.IsActive = 1
          AND l.DisbursementDate IS NOT NULL
        ORDER BY p.PaymentDate DESC, p.PaymentId DESC
    ");
    $stmt->execute([$borrower['borrower_account_id']]);
    $payments = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    $totalPayments = $payments[0]['TotalPayments'] ?? 0;
    $paymentCount = $payments[0]['PaymentCount'] ?? 0;
} catch (PDOException $e) {
    error_log('Borrower payment history loading failed.');
    http_response_code(503);
    exit('Unable to load payment history. Please try again later.');
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Payment History | Borrower Portal</title>
    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <link rel="stylesheet" href="css/applications.css">
    <style>
        .payment-summary { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 20px; margin: 16px 0; }
        .payment-summary p { color: #66736B; margin-bottom: 8px; }
        .payment-summary strong { font-size: 24px; color: #183D32; }
        .payment-scroll { overflow-x: auto; }
        .payment-table { width: 100%; border-collapse: collapse; font-size: 14px; }
        .payment-table th, .payment-table td { padding: 12px; border-bottom: 1px solid #DFE5DD; text-align: left; vertical-align: top; }
        .payment-table th { background: #F6F7F4; color: #183D32; white-space: nowrap; }
        .payment-table .amount { text-align: right; white-space: nowrap; font-variant-numeric: tabular-nums; }
        .payment-table .reference { overflow-wrap: anywhere; min-width: 100px; }
        .payment-table a { color: #047857; text-decoration: underline; white-space: nowrap; }
        .payment-table time { white-space: nowrap; }
    </style>
</head>
<body>

<?php require __DIR__ . '/includes/sidebar.php'; ?>

<main class="main-content">

    <header class="topbar">
           <h2>Payment History</h2>
    </header>

    <div class="page-content">
    <section class="welcome-section">
     
        <p>View payments recorded for your released loans.</p>
    </section>

    <section class="profile-card">
        <h2>Payment Summary</h2>
        <div class="payment-summary">
            <div>
                <p>Total Recorded Payments</p>
                <strong><?= peso($totalPayments) ?></strong>
            </div>
            <div>
                <p>Payment Transactions</p>
                <strong><?= escape($paymentCount) ?></strong>
            </div>
        </div>
    </section>

    <section class="profile-card">
        <h2>Payment Transactions</h2>
        <p class="section-description">Most recent payments first. Amounts reflect recorded transactions.</p>
        <?php if (!$payments): ?>
            <p>No recorded payments yet.</p>
        <?php else: ?>
            <div class="payment-scroll">
                <table class="payment-table">
                    <thead>
                        <tr>
                            <th scope="col">Payment</th>
                            <th scope="col">Date</th>
                            <th scope="col">Loan</th>
                            <th scope="col">Method</th>
                            <th scope="col">Reference</th>
                            <th scope="col" class="amount">Amount Paid</th>
                            <th scope="col" class="amount">Principal</th>
                            <th scope="col" class="amount">Interest</th>
                            <th scope="col" class="amount">Penalty</th>
                            <th scope="col" class="amount">Charges</th>
                        </tr>
                    </thead>
                    <tbody>
                        <?php foreach ($payments as $payment): ?>
                            <tr>
                                <td>#<?= escape($payment['PaymentId']) ?></td>
                                <td><time><?= escape(date('M d, Y h:i A', strtotime($payment['PaymentDate']))) ?></time></td>
                                <td><a href="loan-details.php?id=<?= escape($payment['LoanId']) ?>">#<?= escape($payment['LoanId']) ?></a></td>
                                <td><?= escape($payment['PaymentMethod']) ?></td>
                                <td class="reference"><?= escape(trim((string) $payment['ReferenceNumber']) !== '' ? $payment['ReferenceNumber'] : 'Not specified') ?></td>
                                <td class="amount"><strong><?= peso($payment['PaymentAmount']) ?></strong></td>
                                <td class="amount"><?= peso($payment['PrincipalPaid']) ?></td>
                                <td class="amount"><?= peso($payment['InterestPaid']) ?></td>
                                <td class="amount"><?= peso($payment['PenaltyPaid']) ?></td>
                                <td class="amount"><?= peso($payment['ChargesPaid']) ?></td>
                            </tr>
                        <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        <?php endif; ?>
        <div class="form-actions">
            <a href="my-loans.php" class="btn-secondary">My Loans</a>
        </div>
    </section>
</div>
</body>
</html>
