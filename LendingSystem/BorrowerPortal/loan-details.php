<?php
require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();
$loanId = filter_input(INPUT_GET, 'id', FILTER_VALIDATE_INT, [
    'options' => ['min_range' => 1, 'max_range' => 2147483647]
]);

if (!$loanId) {
    header('Location: my-loans.php');
    exit;
}

function escape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

function peso($value): string
{
    return '₱' . number_format((float) $value, 2);
}

function displayDate($value): string
{
    return $value ? date('M d, Y', strtotime($value)) : 'Not specified';
}

try {
    $conn = getConnection();

    // Both queries independently enforce ownership and disbursement.
    $ownership = "
        INNER JOIN dbo.BorrowerAccounts ba ON ba.CustomerId = l.CustomerId
        INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
        WHERE l.LoanId = ?
          AND ba.BorrowerAccountId = ?
          AND ba.IsActive = 1
          AND ba.EmailVerifiedAt IS NOT NULL
          AND c.IsActive = 1
          AND l.DisbursementDate IS NOT NULL";

    $params = [$loanId, $borrower['borrower_account_id']];
    $stmt = $conn->prepare("
        SELECT l.LoanId, l.LoanAmount, l.TotalInterest, l.TotalPayable,
               l.MonthlyAmortization, l.OutstandingBalance, l.TermMonths,
               l.LoanStatus, l.DisbursementDate, l.MaturityDate
        FROM dbo.Loans l
        " . $ownership);
    $stmt->execute($params);
    $loan = $stmt->fetch(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    if (!$loan) {
        http_response_code(404);
        exit('Loan not found.');
    }

    $stmt = $conn->prepare("
        SELECT ps.InstallmentNumber, ps.DueDate, ps.PrincipalDue,
               ps.InterestDue, ps.ServiceChargeDue, ps.TotalDue,
               ps.AmountPaid, ps.PaymentStatus, ps.PaidDate,
               CASE WHEN ps.TotalDue > ps.AmountPaid
                    THEN ps.TotalDue - ps.AmountPaid ELSE 0 END AS RemainingDue,
               CASE WHEN ps.DueDate < CAST(SYSDATETIME() AS date)
                         AND ps.TotalDue > ps.AmountPaid
                    THEN 1 ELSE 0 END AS IsPastDue
        FROM dbo.PaymentSchedules ps
        INNER JOIN dbo.Loans l ON l.LoanId = ps.LoanId
        " . $ownership . "
        ORDER BY ps.InstallmentNumber, ps.ScheduleId");
    $stmt->execute($params);
    $schedule = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    $stmt = $conn->prepare("
        SELECT p.PenaltyId, p.PenaltyDate, p.PenaltyAmount,
               p.IsPaid, p.PaidDate, ps.InstallmentNumber
        FROM dbo.Penalties p
        INNER JOIN dbo.Loans l ON l.LoanId = p.LoanId
        LEFT JOIN dbo.PaymentSchedules ps
            ON ps.ScheduleId = p.ScheduleId AND ps.LoanId = p.LoanId
        " . $ownership . "
        ORDER BY p.PenaltyDate DESC, p.PenaltyId DESC");
    $stmt->execute($params);
    $penalties = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();
} catch (PDOException $e) {
    error_log('Borrower loan details loading failed.');
    http_response_code(503);
    exit('Unable to load loan details. Please try again later.');
}

$pastDueCount = count(array_filter($schedule, function ($row) {
    return (int) $row['IsPastDue'] === 1;
}));
$statusClass = strtolower(str_replace(' ', '-', $loan['LoanStatus']));
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Loan Details | Borrower Portal</title>
    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <link rel="stylesheet" href="css/applications.css">
    <style>
        .schedule-scroll { overflow-x: auto; }
        .schedule-table { width: 100%; border-collapse: collapse; font-size: 14px; }
        .schedule-table th, .schedule-table td { padding: 12px; border-bottom: 1px solid #DFE5DD; text-align: left; white-space: nowrap; }
        .schedule-table th { background: #F6F7F4; color: #183D32; }
        .schedule-table .amount { text-align: right; font-variant-numeric: tabular-nums; }
        .schedule-table tr.past-due { background: #FFF5F5; }
        .past-due-label { color: #B91C1C; font-weight: 600; }
        .past-due-notice { color: #B91C1C; margin: 12px 0; }
    </style>
</head>
<body>
<header class="topbar">
    <h2>Lending System</h2>
    <a href="my-loans.php" class="btn-secondary">Back to My Loans</a>
</header>
<main class="page-content" style="max-width: 1200px;">
    <section class="welcome-section">
        <h1>Loan Details</h1>
        <p>Loan #<?= escape($loan['LoanId']) ?></p>
    </section>

    <section class="profile-card">
        <h2>Loan Summary</h2>
        <p style="margin: 12px 0;">
            <span class="status-badge <?= escape($statusClass) ?>"><?= escape($loan['LoanStatus']) ?></span>
        </p>
        <div class="form-grid">
            <?php foreach ([
                'Loan Amount' => 'LoanAmount',
                'Outstanding Balance' => 'OutstandingBalance',
                'Total Interest' => 'TotalInterest',
                'Total Payable' => 'TotalPayable',
                'Monthly Amortization' => 'MonthlyAmortization'
            ] as $label => $field): ?>
                <div class="form-group">
                    <label><?= escape($label) ?></label>
                    <strong><?= peso($loan[$field]) ?></strong>
                </div>
            <?php endforeach; ?>
            <div class="form-group">
                <label>Loan Term</label>
                <strong><?= escape($loan['TermMonths']) ?> months</strong>
            </div>
            <div class="form-group">
                <label>Disbursement Date</label>
                <strong><?= escape(displayDate($loan['DisbursementDate'])) ?></strong>
            </div>
            <div class="form-group">
                <label>Maturity Date</label>
                <strong><?= escape(displayDate($loan['MaturityDate'])) ?></strong>
            </div>
        </div>
    </section>

    <section class="profile-card">
        <h2>Payment Schedule</h2>
        <p class="section-description">Your recorded installments and payment progress.</p>
        <?php if ($pastDueCount > 0): ?>
            <p class="past-due-notice">
                <?= escape($pastDueCount) ?> installment(s) past due with unpaid scheduled amounts.
            </p>
        <?php endif; ?>
        <?php if (!$schedule): ?>
            <p>No payment schedule is available for this loan yet.</p>
        <?php else: ?>
            <div class="schedule-scroll">
                <table class="schedule-table">
                    <thead><tr>
                        <th scope="col">No.</th>
                        <th scope="col">Due Date</th>
                        <th scope="col" class="amount">Principal</th>
                        <th scope="col" class="amount">Interest</th>
                        <th scope="col" class="amount">Service Charge</th>
                        <th scope="col" class="amount">Total Due</th>
                        <th scope="col" class="amount">Amount Paid</th>
                        <th scope="col" class="amount">Remaining Due</th>
                        <th scope="col">Status</th>
                        <th scope="col">Paid Date</th>
                    </tr></thead>
                    <tbody>
                    <?php foreach ($schedule as $row): ?>
                        <tr class="<?= (int) $row['IsPastDue'] === 1 ? 'past-due' : '' ?>">
                            <td><?= escape($row['InstallmentNumber']) ?></td>
                            <td><?= escape(displayDate($row['DueDate'])) ?></td>
                            <?php foreach (['PrincipalDue', 'InterestDue', 'ServiceChargeDue', 'TotalDue', 'AmountPaid'] as $field): ?>
                                <td class="amount"><?= peso($row[$field]) ?></td>
                            <?php endforeach; ?>
                            <td class="amount"><?= peso($row['RemainingDue']) ?></td>
                            <td>
                                <span class="status-badge <?= escape(strtolower(str_replace(' ', '-', $row['PaymentStatus']))) ?>"><?= escape($row['PaymentStatus']) ?></span>
                                <?php if ((int) $row['IsPastDue'] === 1): ?>
                                    <span class="past-due-label">Past due</span>
                                <?php endif; ?>
                            </td>
                            <td><?= $row['PaidDate'] ? escape(displayDate($row['PaidDate'])) : '—' ?></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
            <p style="margin-top: 16px; color: #66736B;">Remaining due is the scheduled total less recorded payments, with a minimum of zero. Past due means the due date has passed and a scheduled balance remains; it does not determine penalty eligibility. Separate penalties are shown below.</p>
        <?php endif; ?>
    </section>
    <section class="profile-card">
        <h2>Penalty History</h2>
        <p class="section-description">Penalties recorded for this loan. Amounts shown are original recorded charges, not calculated remaining penalty balances.</p>
        <?php if (!$penalties): ?>
            <p>No recorded penalties.</p>
        <?php else: ?>
            <div class="schedule-scroll">
                <table class="schedule-table">
                    <thead><tr>
                        <th scope="col">Date</th>
                        <th scope="col">Installment</th>
                        <th scope="col" class="amount">Penalty Amount</th>
                        <th scope="col">Status</th>
                        <th scope="col">Paid Date</th>
                    </tr></thead>
                    <tbody>
                    <?php foreach ($penalties as $penalty): ?>
                        <tr>
                            <td><?= escape(displayDate($penalty['PenaltyDate'])) ?></td>
                            <td><?= escape($penalty['InstallmentNumber'] ?? 'Not specified') ?></td>
                            <td class="amount"><?= peso($penalty['PenaltyAmount']) ?></td>
                            <td><?= (int) $penalty['IsPaid'] === 1 ? 'Paid' : 'Not fully paid' ?></td>
                            <td><?= escape(displayDate($penalty['PaidDate'])) ?></td>
                        </tr>
                    <?php endforeach; ?>
                    </tbody>
                </table>
            </div>
        <?php endif; ?>
    </section>
    <div class="form-actions">
        <a href="my-loans.php" class="btn-secondary">Back to My Loans</a>
    </div>
</main>
</body>
</html>
