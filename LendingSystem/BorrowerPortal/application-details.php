
<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

$submissionId = filter_input(
    INPUT_GET,
    'id',
    FILTER_VALIDATE_INT
);
$recordType = $_GET['type'] ?? 'submission';

if (!$submissionId || $submissionId < 1 ||
    !in_array($recordType, ['submission', 'application'], true)) {
    header('Location: applications.php');
    exit;
}

try {

    $conn = getConnection();

    if ($recordType === 'application') {
        $stmt = $conn->prepare("
            SELECT la.*, la.ApplicationDate AS SubmittedAt,
                p.ProductName, t.TermMonths
            FROM dbo.LoanApplications la
            INNER JOIN dbo.LoanProductTerms t
                ON la.LoanProductTermId = t.LoanProductTermId
            INNER JOIN dbo.LoanProducts p
                ON t.LoanProductId = p.LoanProductId
            WHERE la.ApplicationId = ? AND la.CustomerId = ?
        ");
        $stmt->execute([$submissionId, $borrower['customer_id']]);
    } else {
        $stmt = $conn->prepare("
            SELECT s.*, p.ProductName, t.TermMonths, a.ApplicationStatus
            FROM dbo.OnlineLoanSubmissions s
            INNER JOIN dbo.LoanProductTerms t
                ON s.LoanProductTermId = t.LoanProductTermId
            INNER JOIN dbo.LoanProducts p
                ON t.LoanProductId = p.LoanProductId
            LEFT JOIN dbo.LoanApplications a
                ON s.ApplicationId = a.ApplicationId
                AND a.CustomerId = ?
            WHERE s.SubmissionId = ?
                AND s.BorrowerAccountId = ?
        ");
        $stmt->execute([
            $borrower['customer_id'],
            $submissionId,
            $borrower['borrower_account_id']
        ]);
    }

    $application = $stmt->fetch(PDO::FETCH_ASSOC);

    $stmt->closeCursor();

    if (!$application) {
        http_response_code(404);
        exit('Application not found.');
    }

$historyQuery = $recordType === 'application'
    ? "SELECT h.PreviousStatus, h.NewStatus, h.ChangedAt
       FROM dbo.LoanApplicationHistory h
       INNER JOIN dbo.LoanApplications a ON h.ApplicationId = a.ApplicationId
       WHERE h.ApplicationId = ? AND a.CustomerId = ?
       ORDER BY h.HistoryId DESC"
    : "SELECT h.PreviousStatus, h.NewStatus, h.ChangedAt
       FROM dbo.OnlineLoanSubmissionHistory h
       INNER JOIN dbo.OnlineLoanSubmissions s ON h.SubmissionId = s.SubmissionId
       WHERE h.SubmissionId = ? AND s.BorrowerAccountId = ?
       ORDER BY h.HistoryId DESC";
$stmt = $conn->prepare($historyQuery);
$stmt->execute([
    $submissionId,
    $recordType === 'application'
        ? $borrower['customer_id']
        : $borrower['borrower_account_id']
]);

$history = $stmt->fetchAll(PDO::FETCH_ASSOC);

$stmt->closeCursor();


} catch (PDOException $e) {

    error_log('Application details loading failed.');

    http_response_code(503);
    exit('Unable to load application details.');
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

function formatDate($value): string
{
    if (!$value) {
        return 'Not specified';
    }

    return date('M d, Y', strtotime($value));
}

$status = $recordType === 'application'
    ? $application['ApplicationStatus']
    : $application['SubmissionStatus'];

if ($recordType === 'submission' && $status === 'Converted') {
    $status = $application['ApplicationStatus']
        ?? 'Forwarded for Evaluation';
}

$statusClass = strtolower(str_replace(' ', '-', $status));

$reference = 'APP-' . str_pad(
    $submissionId,
    5,
    '0',
    STR_PAD_LEFT
);

?>

<!DOCTYPE html>
<html lang="en">
<head>

    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>Application Details | Borrower Portal</title>

    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <link rel="stylesheet" href="css/applications.css">

</head>
<body>

    <header class="topbar">

        <h2>Lending System</h2>

        <a href="applications.php" class="btn-secondary">
            Back to Applications
        </a>

    </header>

    <main class="page-content" style="max-width: 1000px;">

        <section class="welcome-section">

            <h1>Application Details</h1>

            <p>Reference No. <?= escape($reference) ?></p>

        </section>

        <!-- Application status -->

        <section class="profile-card">

            <h2>Application Status</h2>

            <p class="section-description">
                Current progress of your application.
            </p>

            <span class="status-badge <?= escape($statusClass) ?>">
                <?= escape($status) ?>
            </span>

            <?php if ($status === 'Submitted'): ?>

                <p style="margin-top: 15px;">
                    Your application has been received
                    and is waiting for staff review.
                </p>

            <?php endif; ?>

<?php if ($status === 'Needs Revision'): ?>

    <div style="margin-top: 20px;">

        <h3>Revision Instructions</h3>

        <p style="margin: 12px 0; white-space: pre-wrap;">
            <?= escape(
                trim($application['BorrowerRevisionMessage'] ?? '')
                ?: 'Please contact staff for revision instructions.'
            ) ?>
        </p>

        <a href="apply.php?<?= $recordType === 'application'
            ? 'revision_application_id='
            : 'revision_id=' ?><?= escape($submissionId) ?>"
           class="btn-primary">
            Revise Application
        </a>

    </div>

<?php endif; ?>


        </section>

        <!-- Loan information -->

        <section class="profile-card">

            <h2>Loan Information</h2>

            <p class="section-description">
                Your submitted loan details.
            </p>

            <div class="form-grid">

                <div class="form-group">
                    <label>Loan Product</label>
                    <strong>
                        <?= escape($application['ProductName']) ?>
                    </strong>
                </div>

                <div class="form-group">
                    <label>Requested Amount</label>
                    <strong>
                        <?= peso($application['RequestedAmount']) ?>
                    </strong>
                </div>

                <div class="form-group">
                    <label>Loan Term</label>
                    <strong>
                        <?= escape($application['TermMonths']) ?>
                        months
                    </strong>
                </div>

                <div class="form-group">
                    <label>Date Submitted</label>
                    <strong>
                        <?= escape(formatDate(
                            $application['SubmittedAt']
                        )) ?>
                    </strong>
                </div>

                <div class="form-group">
                    <label>Desired Release Date</label>
                    <strong>
                        <?= escape(formatDate(
                            $application['DesiredReleaseDate']
                        )) ?>
                    </strong>
                </div>

                <div class="form-group full-width">
                    <label>Loan Purpose</label>
                    <p>
                        <?= escape($application['LoanPurpose']) ?>
                    </p>
                </div>

            </div>

        </section>

        <!-- Collateral information -->

        <?php if ($application['CollateralDescription'] !== null): ?>

            <section class="profile-card">

                <h2>Collateral Information</h2>

                <div class="form-grid">

                    <div class="form-group full-width">
                        <label>Description</label>
                        <p>
                            <?= escape(
                                $application['CollateralDescription']
                            ) ?>
                        </p>
                    </div>

                    <div class="form-group">
                        <label>Estimated Value</label>
                        <strong>
                            <?= $application['CollateralEstimatedValue'] === null
                                ? 'Not specified'
                                : peso($application['CollateralEstimatedValue']) ?>
                        </strong>
                    </div>

                    <div class="form-group">
                        <label>Collateral Owner</label>
                        <strong>
                            <?= escape($application['CollateralOwner']) ?>
                        </strong>
                    </div>

                </div>

            </section>

        <?php endif; ?>

<section class="profile-card">

    <h2>Application History</h2>

    <p class="section-description">
        Track the progress of your application.
    </p>

    <?php if ($history): ?>

        <?php foreach ($history as $record): ?>

            <div style="padding: 15px 0;
                        border-bottom: 1px solid #DFE5DD;">

                <strong>
                    <?= escape($record['NewStatus']) ?>
                </strong>

                <p style="margin-top: 5px; color: #66736B;">
                    <?= escape(date(
                        'M d, Y h:i A',
                        strtotime($record['ChangedAt'])
                    )) ?>
                </p>

            </div>

        <?php endforeach; ?>

    <?php else: ?>

        <p>No application history available.</p>

    <?php endif; ?>

</section>

        <div class="form-actions">

            <a href="applications.php" class="btn-secondary">
                Back to Applications
            </a>

        </div>

    </main>

</body>
</html>
