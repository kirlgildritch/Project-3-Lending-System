
<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

try {

    $conn = getConnection();

    $legacyStmt = $conn->prepare("
        SELECT
            s.SubmissionId AS RecordId,
            p.ProductName,
            t.TermMonths,
            s.RequestedAmount,
            s.LoanPurpose,
            s.SubmissionStatus,
            s.SubmittedAt,
            s.ApplicationId,
            a.ApplicationStatus,
            N'submission' AS RecordType
        FROM dbo.OnlineLoanSubmissions s

        INNER JOIN dbo.LoanProductTerms t
            ON s.LoanProductTermId = t.LoanProductTermId

        INNER JOIN dbo.LoanProducts p
            ON t.LoanProductId = p.LoanProductId

        LEFT JOIN dbo.LoanApplications a
            ON s.ApplicationId = a.ApplicationId
            AND a.CustomerId = ?

        WHERE s.BorrowerAccountId = ?

    ");

    $legacyStmt->execute([
        $borrower['customer_id'],
        $borrower['borrower_account_id']
    ]);

    $legacyApplications = $legacyStmt->fetchAll(PDO::FETCH_ASSOC);
    $legacyStmt->closeCursor();

    $directStmt = $conn->prepare("
        SELECT
            la.ApplicationId AS RecordId,
            p.ProductName,
            t.TermMonths,
            la.RequestedAmount,
            la.LoanPurpose,
            la.ApplicationStatus AS SubmissionStatus,
            la.ApplicationDate AS SubmittedAt,
            la.ApplicationId,
            la.ApplicationStatus,
            N'application' AS RecordType
        FROM dbo.LoanApplications la
        INNER JOIN dbo.LoanProductTerms t
            ON la.LoanProductTermId = t.LoanProductTermId
        INNER JOIN dbo.LoanProducts p
            ON t.LoanProductId = p.LoanProductId
        WHERE la.CustomerId = ?
          AND NOT EXISTS (
              SELECT 1
              FROM dbo.OnlineLoanSubmissions s
              WHERE s.ApplicationId = la.ApplicationId
          )
    ");
    $directStmt->execute([$borrower['customer_id']]);
    $directApplications = $directStmt->fetchAll(PDO::FETCH_ASSOC);
    $directStmt->closeCursor();

    $applications = array_merge($legacyApplications, $directApplications);
    usort($applications, static function (array $left, array $right): int {
        $dateOrder = strtotime($right['SubmittedAt']) <=> strtotime($left['SubmittedAt']);
        return $dateOrder !== 0
            ? $dateOrder
            : ((int) $right['RecordId'] <=> (int) $left['RecordId']);
    });

} catch (PDOException $e) {

    error_log('Application records loading failed.');

    http_response_code(503);

    exit('Unable to load your applications.');
}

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
    return '₱' . number_format((float) $amount, 2);
}

function getApplicationStatus(array $application): string
{
    if ($application['RecordType'] === 'application') {
        return $application['ApplicationStatus'];
    }

    if ($application['SubmissionStatus'] === 'Converted') {

        return $application['ApplicationStatus']
            ?? 'Forwarded for Evaluation';
    }

    return $application['SubmissionStatus'];
}

$total = count($applications);

$submitted = 0;
$underReview = 0;
$approved = 0;

foreach ($applications as $application) {

    $status = getApplicationStatus($application);

    if (in_array($status, ['Submitted', 'Pending'], true)) {
        $submitted++;
    }

    if (in_array($status, [
        'Under Review',
        'Needs Revision',
        'Forwarded for Evaluation'
    ], true)) {
        $underReview++;
    }

    if (in_array($status, [
        'Approved',
        'Released'
    ], true)) {
        $approved++;
    }
}

?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>My Applications | Borrower Portal</title>

    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/applications.css">
</head>
<body>

   <?php require __DIR__ . '/includes/sidebar.php'; ?>

    <main class="main-content">

        <header class="topbar">
            <h2>My Applications</h2>

        </header>

        <div class="page-content">

            <?php if (!empty($_SESSION['application_message'])): ?>
                <section class="applications-section" role="status">
                    <p><?= escape($_SESSION['application_message']) ?></p>
                </section>
                <?php unset($_SESSION['application_message']); ?>
            <?php endif; ?>

            <section class="welcome-section">

               

                <p>Track your submitted loan applications.</p>

            </section>

            <section class="summary-grid">

                <div class="summary-card">
                    <p>Total Applications</p>
                    <h2><?= $total ?></h2>
                </div>

                <div class="summary-card">
                    <p>Submitted</p>
                    <h2><?= $submitted ?></h2>
                </div>

                <div class="summary-card">
                    <p>Under Review</p>
                    <h2><?= $underReview ?></h2>
                </div>

                <div class="summary-card">
                    <p>Approved / Released</p>
                    <h2><?= $approved ?></h2>
                </div>

            </section>

            <section class="applications-section">

                <div class="section-header">

                    <h2>Application Records</h2>

                    <a href="products.php" class="btn-primary">
                        + New Application
                    </a>

                </div>

                <?php if ($applications): ?>

                    <div class="table-container">

                        <table class="applications-table">

                            <thead>
                                <tr>
                                    <th>Reference No.</th>
                                    <th>Loan Product</th>
                                    <th>Amount</th>
                                    <th>Term</th>
                                    <th>Date Submitted</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>

                            <tbody>

                                <?php foreach ($applications as $application): ?>

                                    <?php

                                    $status = getApplicationStatus(
                                        $application
                                    );

                                    $statusClass = strtolower(
                                        str_replace(' ', '-', $status)
                                    );

                                    ?>

                                    <tr>

                                        <td>
                                            APP-<?= str_pad(
                                                $application['RecordId'],
                                                5,
                                                '0',
                                                STR_PAD_LEFT
                                            ) ?>
                                        </td>

                                        <td>
                                            <?= escape($application['ProductName']) ?>
                                        </td>

                                        <td>
                                            <?= peso($application['RequestedAmount']) ?>
                                        </td>

                                        <td>
                                            <?= escape($application['TermMonths']) ?>
                                            months
                                        </td>

                                        <td>
                                            <?= escape(date(
                                                'M d, Y',
                                                strtotime($application['SubmittedAt'])
                                            )) ?>
                                        </td>

                                        <td>
                                            <span class="status-badge <?= escape($statusClass) ?>">
                                                <?= escape($status) ?>
                                            </span>
                                        </td>

                                        <td>
                                            <a href="application-details.php?type=<?= escape($application['RecordType']) ?>&amp;id=<?= escape($application['RecordId']) ?>"
                                            class="btn-view">
                                                View Details
                                            </a>
                                        </td>

                                    </tr>

                                <?php endforeach; ?>

                            </tbody>

                        </table>

                    </div>

                <?php else: ?>

                    <div class="empty-state">

                        <h3>No applications yet</h3>

                        <p>Submit an application to get started.</p>

                    </div>

                <?php endif; ?>

            </section>

        </div>

    </main>

</body>
</html>
