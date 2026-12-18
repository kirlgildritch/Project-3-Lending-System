
<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

function escape($value): string
{
    return htmlspecialchars(
        (string) ($value ?? ''),
        ENT_QUOTES,
        'UTF-8'
    );
}

function peso($amount): string
{
    return $amount === null
        ? 'Not available'
        : '₱' . number_format((float) $amount, 2);
}

try {
    $conn = getConnection();

    $stmt = $conn->prepare("
        SELECT
            l.LoanId,
            l.LoanAmount,
            l.OutstandingBalance,
            l.MonthlyAmortization,
            l.TermMonths,
            l.LoanStatus,
            l.DisbursementDate,
            COALESCE((
                SELECT SUM(p.PenaltyAmount)
                FROM dbo.Penalties p
                WHERE p.LoanId = l.LoanId
                    AND p.IsPaid = 0
            ), 0) AS OutstandingPenalties

        FROM dbo.Loans l

        INNER JOIN dbo.BorrowerAccounts ba
            ON ba.CustomerId = l.CustomerId

        INNER JOIN dbo.Customers c
            ON c.CustomerId = l.CustomerId

        WHERE ba.BorrowerAccountId = ?
            AND ba.IsActive = 1
            AND ba.EmailVerifiedAt IS NOT NULL
            AND c.IsActive = 1
            AND l.DisbursementDate IS NOT NULL

        ORDER BY l.DisbursementDate DESC, l.LoanId DESC
    ");

    $stmt->execute([
        $borrower['borrower_account_id']
    ]);

    $loans = $stmt->fetchAll(PDO::FETCH_ASSOC);

    $stmt->closeCursor();

} catch (PDOException $e) {

    error_log('Borrower loan listing failed.');

    http_response_code(503);

    exit('Unable to load your loans. Please try again later.');
}

?>

<!DOCTYPE html>
<html lang="en">

<head>

    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>My Loans | Borrower Portal</title>

    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <link rel="stylesheet" href="css/applications.css">

</head>

<body>

    <?php require __DIR__ . '/includes/sidebar.php'; ?>

    <main class="main-content">

        <header class="topbar">

            <h2>My Loans</h2>


        </header>

        <div class="page-content">

            <section class="welcome-section">
                <p>
                    View your released loans and their current balances.
                </p>

            </section>

            <?php if (!$loans): ?>

                <section class="profile-card">

                    <h2>No released loans yet</h2>

                    <p>
                        Approved applications will appear here
                        after disbursement.
                    </p>

                    <div class="form-actions">

                        <a class="btn-secondary"
                           href="applications.php">

                            My Applications

                        </a>

                    </div>

                </section>

            <?php endif; ?>

            <?php foreach ($loans as $loan): ?>

                <section class="profile-card">

                    <h2>
                        Loan #<?= escape($loan['LoanId']) ?>
                    </h2>

                    <p style="margin: 12px 0;">

                        <span class="status-badge <?= escape(
                            strtolower(
                                str_replace(
                                    ' ',
                                    '-',
                                    $loan['LoanStatus']
                                )
                            )
                        ) ?>">

                            <?= escape($loan['LoanStatus']) ?>

                        </span>

                    </p>

                    <div class="form-grid">

                        <div class="form-group">

                            <label>Loan Amount</label>

                            <strong>
                                <?= peso($loan['LoanAmount']) ?>
                            </strong>

                        </div>

                        <div class="form-group">

                            <label>Outstanding Balance</label>

                            <strong>
                                <?= peso($loan['OutstandingBalance']) ?>
                            </strong>

                        </div>


                        <div class="form-group">

                            <label>Outstanding Penalties</label>

                            <strong style="color: <?= $loan['OutstandingPenalties'] > 0
                                ? '#B91C1C'
                                : '#183D32' ?>;">

                                <?= peso($loan['OutstandingPenalties']) ?>

                            </strong>

                        </div>


                        <div class="form-group">

                            <label>Monthly Amortization</label>

                            <strong>
                                <?= peso($loan['MonthlyAmortization']) ?>
                            </strong>

                        </div>

                        <div class="form-group">

                            <label>Loan Term</label>

                            <strong>
                                <?= escape($loan['TermMonths']) ?> months
                            </strong>

                        </div>

                        <div class="form-group">

                            <label>Disbursement Date</label>

                            <strong>
                                <?= escape(date(
                                    'M d, Y',
                                    strtotime($loan['DisbursementDate'])
                                )) ?>
                            </strong>

                        </div>

                    </div>

                    <div class="form-actions">

                        <a href="loan-details.php?id=<?= escape($loan['LoanId']) ?>"
                           class="btn-primary">

                            View Loan Details

                        </a>

                    </div>

                </section>

            <?php endforeach; ?>

        </div>

    </main>

</body>

</html>
