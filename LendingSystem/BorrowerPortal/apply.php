<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

if (empty($borrower['customer_id'])) {
    http_response_code(403);
    ?>
    <!DOCTYPE html>
    <html lang="en">
    <head>
        <meta charset="UTF-8">
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <title>Account Linking Required | Borrower Portal</title>
        <link rel="stylesheet" href="css/dashboard.css">
        <link rel="stylesheet" href="css/application-access.css">
    </head>
    <body>
        <main class="application-access-page">
            <header class="topbar">
                <h2>Lending System</h2>
                <span class="account-status">Borrower Portal</span>
            </header>

            <section class="application-access-backdrop">
                <div class="application-access-dialog"
                     role="alertdialog"
                     aria-modal="true"
                     aria-labelledby="account-link-title"
                     aria-describedby="account-link-message">
                    <div class="application-access-heading">
                        <span class="application-access-icon" aria-hidden="true">!</span>
                        <div>
                            <p class="application-access-eyebrow">Loan application</p>
                            <h1 id="account-link-title">Account linking required</h1>
                        </div>
                    </div>

                    <p id="account-link-message">
                        Your borrower portal account must be linked to an active customer
                        record before you can apply. Please contact the lending office to
                        link your account.
                    </p>

                    <div class="application-access-actions">
                        <a class="btn-primary" href="products.php" autofocus>
                            Back to Loan Products
                        </a>
                    </div>
                </div>
            </section>
        </main>
    </body>
    </html>
    <?php
    exit;
}


$productId = filter_input(
    INPUT_GET,
    'product_id',
    FILTER_VALIDATE_INT
);

$isLegacyRevision = array_key_exists('revision_id', $_GET);
$isApplicationRevision = array_key_exists('revision_application_id', $_GET);
$isRevision = $isLegacyRevision || $isApplicationRevision;
$revisionId = $isLegacyRevision
    ? filter_input(INPUT_GET, 'revision_id', FILTER_VALIDATE_INT)
    : null;
$revisionApplicationId = $isApplicationRevision
    ? filter_input(INPUT_GET, 'revision_application_id', FILTER_VALIDATE_INT)
    : null;
$revision = null;

if ($isLegacyRevision && $isApplicationRevision) {
    http_response_code(400);
    exit('Invalid application request.');
}

if (($isLegacyRevision && (!$revisionId || $revisionId < 1)) ||
    ($isApplicationRevision && (!$revisionApplicationId || $revisionApplicationId < 1))) {
    http_response_code(404);
    exit('Application not found.');
}

if (!$isRevision && (!$productId || $productId < 1)) {
    header('Location: products.php');
    exit;
}

try {
    $conn = getConnection();

    // Legacy submissions keep their existing revision route during cutover.
    if ($isLegacyRevision) {
        $stmt = $conn->prepare("
            SELECT s.*, t.LoanProductId,
                CONVERT(char(10), s.DesiredReleaseDate, 23) AS ReleaseDateInput,
                CONVERT(varchar(33), s.ReviewedAt, 126) AS RevisionVersion
            FROM dbo.OnlineLoanSubmissions s
            INNER JOIN dbo.LoanProductTerms t
                ON t.LoanProductTermId = s.LoanProductTermId
            WHERE s.SubmissionId = ?
                AND s.BorrowerAccountId = ?
                AND s.SubmissionStatus = 'Needs Revision'
                AND s.ApplicationId IS NULL
        ");
        $stmt->execute([$revisionId, $borrower['borrower_account_id']]);
        $revision = $stmt->fetch(PDO::FETCH_ASSOC);
        $stmt->closeCursor();

        if (!$revision) {
            http_response_code(404);
            exit('Application not found or no longer available for revision.');
        }
        $productId = (int) $revision['LoanProductId'];
    }

    // New portal applications are revised directly on their linked application record.
    if ($isApplicationRevision) {
        $stmt = $conn->prepare("
            SELECT la.*, t.LoanProductId,
                CONVERT(char(10), la.DesiredReleaseDate, 23) AS ReleaseDateInput,
                CONVERT(varchar(33), revisionHistory.ChangedAt, 126) AS RevisionVersion
            FROM dbo.LoanApplications la
            INNER JOIN dbo.LoanProductTerms t
                ON t.LoanProductTermId = la.LoanProductTermId
            OUTER APPLY (
                SELECT TOP (1) ChangedAt
                FROM dbo.LoanApplicationHistory
                WHERE ApplicationId = la.ApplicationId
                    AND NewStatus = 'Needs Revision'
                ORDER BY ChangedAt DESC, HistoryId DESC
            ) revisionHistory
            WHERE la.ApplicationId = ?
                AND la.CustomerId = ?
                AND la.ApplicationStatus = 'Needs Revision'
                AND revisionHistory.ChangedAt IS NOT NULL
        ");
        $stmt->execute([$revisionApplicationId, $borrower['customer_id']]);
        $revision = $stmt->fetch(PDO::FETCH_ASSOC);
        $stmt->closeCursor();

        if (!$revision) {
            http_response_code(404);
            exit('Application not found or no longer available for revision.');
        }
        $productId = (int) $revision['LoanProductId'];
    }

    // Check profile completion
    $stmt = $conn->prepare("
        SELECT MonthlyIncome
        FROM dbo.BorrowerProfiles
        WHERE BorrowerAccountId = ?
    ");

    $stmt->execute([
        $borrower['borrower_account_id']
    ]);

    $profile = $stmt->fetch(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    if (!$profile) {
        header('Location: profile.php');
        exit;
    }

    // Load selected product
    $stmt = $conn->prepare("
        SELECT *
        FROM dbo.LoanProducts
        WHERE LoanProductId = ?
            AND IsActive = 1
    ");

    $stmt->execute([$productId]);

    $product = $stmt->fetch(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    if (!$product) {
        if ($isRevision) {
            http_response_code(409);
            exit('This loan product is no longer available. Please contact staff.');
        }
        header('Location: products.php');
        exit;
    }

    // Load available loan terms
    $stmt = $conn->prepare("
        SELECT LoanProductTermId, TermMonths
        FROM dbo.LoanProductTerms
        WHERE LoanProductId = ?
        ORDER BY TermMonths
    ");

    $stmt->execute([$productId]);

    $terms = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    // Load document requirements
    $stmt = $conn->prepare("
        SELECT DocumentName, IsRequired
        FROM dbo.LoanProductDocuments
        WHERE LoanProductId = ?
        ORDER BY DocumentName
    ");

    $stmt->execute([$productId]);

    $documents = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

} catch (PDOException $e) {
    error_log('Loan application loading failed.');
    http_response_code(503);
    exit('Unable to load loan application.');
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

$formValues = [
    'monthlyIncome' => $revision['DeclaredMonthlyIncome'] ?? $profile['MonthlyIncome'] ?? '',
    'monthlyExpenses' => $revision['DeclaredMonthlyExpenses'] ?? '',
    'requestedAmount' => $revision['RequestedAmount'] ?? '',
    'loanProductTermId' => $revision['LoanProductTermId'] ?? '',
    'loanPurpose' => $revision['LoanPurpose'] ?? '',
    'desiredReleaseDate' => $revision['ReleaseDateInput'] ?? '',
    'collateralDescription' => $revision['CollateralDescription'] ?? '',
    'collateralEstimatedValue' => $revision['CollateralEstimatedValue'] ?? '',
    'collateralOwner' => $revision['CollateralOwner'] ?? ''
];
$formAction = $isLegacyRevision
    ? 'apply.php?revision_id=' . $revisionId
    : ($isApplicationRevision
        ? 'apply.php?revision_application_id=' . $revisionApplicationId
        : 'apply.php?product_id=' . $productId);
$backUrl = $isLegacyRevision
    ? 'application-details.php?type=submission&id=' . $revisionId
    : ($isApplicationRevision
        ? 'application-details.php?type=application&id=' . $revisionApplicationId
        : 'products.php');

$message = $isRevision ? '' : ($_SESSION['application_message'] ?? '');
$messageType = $message !== '' ? 'success' : '';

if (!$isRevision) {
    unset($_SESSION['application_message']);
}

if ($_SERVER['REQUEST_METHOD'] === 'POST') {

    try {

        // Validate CSRF token
        $csrfToken = $_POST['csrf_token'] ?? '';

        if (!is_string($csrfToken) ||
            !hash_equals($_SESSION['csrf_token'], $csrfToken)) {

            throw new InvalidArgumentException(
                'Invalid request. Please refresh the page.'
            );
        }

        if ($isRevision) {
            $version = $_POST['revision_version'] ?? null;
            if (!is_string($version) || $version === '' ||
                $version !== $revision['RevisionVersion']) {
                http_response_code(409);
                exit('The review changed. Reopen the application before editing.');
            }
        }

        // Read submitted values
        $fields = [
            'monthlyIncome',
            'monthlyExpenses',
            'requestedAmount',
            'loanProductTermId',
            'loanPurpose',
            'desiredReleaseDate',
            'collateralDescription',
            'collateralEstimatedValue',
            'collateralOwner'
        ];

        $values = [];

        foreach ($fields as $field) {

            $value = $_POST[$field] ?? '';

            if (!is_string($value) ||
                !mb_check_encoding($value, 'UTF-8')) {

                throw new InvalidArgumentException(
                    'Invalid application data.'
                );
            }

            $values[$field] = trim($value);
            $formValues[$field] = $values[$field];
        }

        $amount = $values['requestedAmount'];
        $purpose = $values['loanPurpose'];
        $releaseDate = $values['desiredReleaseDate'];

        $termId = filter_var(
            $values['loanProductTermId'],
            FILTER_VALIDATE_INT,
            ['options' => [
                'min_range' => 1,
                'max_range' => 2147483647
            ]]
        );

        $income = $values['monthlyIncome'];
        $expenses = $values['monthlyExpenses'];
        $moneyPattern = '/^[0-9]{1,16}(\.[0-9]{1,2})?$/D';
        if (!preg_match($moneyPattern, $income) || $income < 1000 || $income > 10000000) {
            throw new InvalidArgumentException('Enter monthly income between ₱1,000 and ₱10,000,000 with up to two decimal places.');
        }
        if (!preg_match($moneyPattern, $expenses)) {
            throw new InvalidArgumentException('Enter monthly living expenses of zero or more with up to two decimal places.');
        }

        // Validate requested amount
        if (!preg_match(
            '/^[0-9]{1,16}(\.[0-9]{1,2})?$/D',
            $amount
        ) || (float) $amount <= 0) {

            throw new InvalidArgumentException(
                'Please enter a valid loan amount.'
            );
        }

        // Validate selected term
        if (!$termId) {
            throw new InvalidArgumentException(
                'Please select a valid loan term.'
            );
        }

        // Validate text lengths
        $limits = [
            'loanPurpose' => 255,
            'collateralDescription' => 255,
            'collateralOwner' => 150
        ];

        foreach ($limits as $field => $limit) {

            $length = strlen(mb_convert_encoding(
                $values[$field],
                'UTF-16LE',
                'UTF-8'
            )) / 2;

            if ($length > $limit) {
                throw new InvalidArgumentException(
                    'One or more fields exceed the allowed length.'
                );
            }
        }

        if ($purpose === '') {
            throw new InvalidArgumentException(
                'Loan purpose is required.'
            );
        }

        // Validate desired release date
        if ($releaseDate !== '') {

            $date = DateTime::createFromFormat(
                '!Y-m-d',
                $releaseDate
            );

            if (!$date ||
                $date->format('Y-m-d') !== $releaseDate ||
                $releaseDate < date('Y-m-d')) {

                throw new InvalidArgumentException(
                    'Please select a valid release date.'
                );
            }
        }

        // Validate collateral
        $requiresCollateral =
            (int) $product['RequiresCollateral'];

        $collateralDescription = null;
        $collateralValue = null;
        $collateralOwner = null;

        if ($requiresCollateral) {

            $collateralDescription =
                $values['collateralDescription'];

            $collateralValue =
                $values['collateralEstimatedValue'];

            $collateralOwner =
                $values['collateralOwner'];

            if ($collateralDescription === '' ||
                $collateralOwner === '' ||
                !preg_match(
                    '/^[0-9]{1,16}(\.[0-9]{1,2})?$/D',
                    $collateralValue
                ) ||
                (float) $collateralValue <= 0) {

                throw new InvalidArgumentException(
                    'Please provide valid collateral information.'
                );
            }
        }

        $conn->beginTransaction();

        // Serialize requests for this borrower, including posts from other sessions.
        $account = $conn->prepare("
            SELECT ba.BorrowerAccountId
            FROM dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
            WHERE ba.BorrowerAccountId = ?
              AND ba.CustomerId = ?
              AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
              AND EXISTS (
                  SELECT 1 FROM dbo.Customers c WITH (UPDLOCK, HOLDLOCK)
                  WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
              )
        ");
        $account->execute([
            $borrower['borrower_account_id'],
            $borrower['customer_id']
        ]);
        $eligible = $account->fetchColumn();
        $account->closeCursor();
        if (!$eligible) {
            throw new InvalidArgumentException('Your account is no longer eligible to submit. Please contact the lending office.');
        }

        // Prevent matching open requests across both legacy submissions and direct applications.
        $duplicate = $conn->prepare("
            SELECT TOP (1) RequestId
            FROM (
                SELECT s.SubmissionId AS RequestId, s.SubmittedAt AS CreatedAt
                FROM dbo.OnlineLoanSubmissions s
                LEFT JOIN dbo.LoanApplications a ON a.ApplicationId = s.ApplicationId
                WHERE s.BorrowerAccountId = ?
                    AND s.SubmissionId <> ?
                    AND s.LoanProductTermId = ?
                    AND s.RequestedAmount = CAST(? AS DECIMAL(18,2))
                    AND s.LoanPurpose = ?
                    AND ISNULL(CONVERT(char(10), s.DesiredReleaseDate, 23), '') = ?
                    AND (
                        s.SubmissionStatus IN ('Submitted', 'Under Review', 'Needs Revision')
                        OR (s.SubmissionStatus = 'Converted'
                            AND a.ApplicationStatus IN ('Pending', 'Under Review', 'Needs Revision', 'Approved')
                            AND NOT EXISTS (
                                SELECT 1 FROM dbo.Loans l WHERE l.ApplicationId = a.ApplicationId
                                    AND l.DisbursementDate IS NOT NULL AND l.DisbursedBy IS NOT NULL
                            ))
                    )

                UNION ALL

                SELECT la.ApplicationId AS RequestId, la.ApplicationDate AS CreatedAt
                FROM dbo.LoanApplications la
                WHERE la.CustomerId = ?
                    AND la.ApplicationId <> ?
                    AND la.LoanProductTermId = ?
                    AND la.RequestedAmount = CAST(? AS DECIMAL(18,2))
                    AND la.LoanPurpose = ?
                    AND ISNULL(CONVERT(char(10), la.DesiredReleaseDate, 23), '') = ?
                    AND la.ApplicationStatus IN ('Pending', 'Under Review', 'Needs Revision', 'Approved')
                    AND NOT EXISTS (
                        SELECT 1 FROM dbo.Loans l WHERE l.ApplicationId = la.ApplicationId
                            AND l.DisbursementDate IS NOT NULL AND l.DisbursedBy IS NOT NULL
                    )
            ) requests
            ORDER BY CreatedAt, RequestId
        ");
        $duplicate->execute([
            $borrower['borrower_account_id'],
            $isLegacyRevision ? $revisionId : 0,
            $termId, $amount, $purpose, $releaseDate,
            $borrower['customer_id'],
            $isApplicationRevision ? $revisionApplicationId : 0,
            $termId, $amount, $purpose, $releaseDate
        ]);
        $existingId = $duplicate->fetchColumn();
        $duplicate->closeCursor();
        if ($existingId !== false) {
            throw new InvalidArgumentException(
                'You already have a matching request in progress. Open My Applications to check its status or make requested revisions.'
            );
        }

        if ($isLegacyRevision) {
            // Update the original submission; never insert a duplicate.
            // Recheck owner, state, review version, product and term at write time.
            $stmt = $conn->prepare("
                UPDATE s
                SET LoanProductTermId = t.LoanProductTermId,
                    RequestedAmount = CAST(? AS DECIMAL(18,2)),
                    DeclaredMonthlyIncome = CAST(? AS DECIMAL(18,2)),
                    DeclaredMonthlyExpenses = CAST(? AS DECIMAL(18,2)),
                    LoanPurpose = ?,
                    DesiredReleaseDate = ?,
                    CollateralDescription = ?,
                    CollateralEstimatedValue = CAST(? AS DECIMAL(18,2)),
                    CollateralOwner = ?,
                    SubmissionStatus = 'Submitted',
                    ReviewedBy = NULL,
                    ReviewedAt = NULL,
                    ReviewRemarks = NULL,
                    BorrowerRevisionMessage = NULL
                OUTPUT INSERTED.SubmissionId
                FROM dbo.OnlineLoanSubmissions s
                INNER JOIN dbo.LoanProductTerms oldTerm
                    ON oldTerm.LoanProductTermId = s.LoanProductTermId
                INNER JOIN dbo.LoanProductTerms t
                    ON t.LoanProductId = oldTerm.LoanProductId
                    AND t.LoanProductTermId = ?
                INNER JOIN dbo.LoanProducts p
                    ON p.LoanProductId = t.LoanProductId
                INNER JOIN dbo.BorrowerAccounts ba
                    ON ba.BorrowerAccountId = s.BorrowerAccountId
                WHERE s.SubmissionId = ?
                    AND s.BorrowerAccountId = ?
                    AND s.SubmissionStatus = 'Needs Revision'
                    AND s.ApplicationId IS NULL
                    AND CONVERT(varchar(33), s.ReviewedAt, 126) = ?
                    AND ba.IsActive = 1
                    AND ba.EmailVerifiedAt IS NOT NULL
                    AND EXISTS (
                        SELECT 1 FROM dbo.Customers c
                        WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
                    )
                    AND p.LoanProductId = ?
                    AND p.IsActive = 1
                    AND p.RequiresCollateral = ?
                    AND CAST(? AS DECIMAL(18,2))
                        BETWEEN p.MinimumAmount AND p.MaximumAmount
                    AND EXISTS (
                        SELECT 1 FROM dbo.BorrowerProfiles bp
                        WHERE bp.BorrowerAccountId = s.BorrowerAccountId
                    )
            ");
            $stmt->execute([
                $amount,
                $income,
                $expenses,
                $purpose,
                $releaseDate === '' ? null : $releaseDate,
                $collateralDescription,
                $collateralValue,
                $collateralOwner,
                $termId,
                $revisionId,
                $borrower['borrower_account_id'],
                $version,
                $productId,
                $requiresCollateral,
                $amount
            ]);
            $submissionId = $stmt->fetchColumn();
            $stmt->closeCursor();

            if (!$submissionId) {
                throw new InvalidArgumentException(
                    'Unable to resubmit. Check the loan terms or reopen the application to refresh its status.'
                );
            }

            $historyStmt = $conn->prepare("
                INSERT INTO dbo.OnlineLoanSubmissionHistory
                    (SubmissionId, PreviousStatus, NewStatus, Remarks, ChangedByBorrowerId)
                VALUES (?, 'Needs Revision', 'Submitted', 'Borrower resubmitted application.', ?)
            ");
            $historyStmt->execute([$submissionId, $borrower['borrower_account_id']]);
            $historyStmt->closeCursor();

            $conn->commit();
            header('Location: application-details.php?type=submission&id=' . $submissionId, true, 303);
            exit;
        }

        if ($isApplicationRevision) {
            $stmt = $conn->prepare("
                UPDATE la
                SET LoanProductTermId = t.LoanProductTermId,
                    RequestedAmount = CAST(? AS DECIMAL(18,2)),
                    LoanPurpose = ?,
                    DesiredReleaseDate = ?,
                    CollateralDescription = ?,
                    CollateralEstimatedValue = CAST(? AS DECIMAL(18,2)),
                    CollateralOwner = ?,
                    DeclaredMonthlyIncome = CAST(? AS DECIMAL(18,2)),
                    DeclaredMonthlyExpenses = CAST(? AS DECIMAL(18,2)),
                    ApplicationStatus = 'Pending',
                    BorrowerRevisionMessage = NULL
                OUTPUT INSERTED.ApplicationId
                FROM dbo.LoanApplications la WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.LoanProductTerms oldTerm
                    ON oldTerm.LoanProductTermId = la.LoanProductTermId
                INNER JOIN dbo.LoanProductTerms t
                    ON t.LoanProductId = oldTerm.LoanProductId
                    AND t.LoanProductTermId = ?
                INNER JOIN dbo.LoanProducts p
                    ON p.LoanProductId = t.LoanProductId
                CROSS APPLY (
                    SELECT TOP (1) CONVERT(varchar(33), h.ChangedAt, 126) AS RevisionVersion
                    FROM dbo.LoanApplicationHistory h
                    WHERE h.ApplicationId = la.ApplicationId
                        AND h.NewStatus = 'Needs Revision'
                    ORDER BY h.ChangedAt DESC, h.HistoryId DESC
                ) latestRevision
                WHERE la.ApplicationId = ?
                    AND la.CustomerId = ?
                    AND la.ApplicationStatus = 'Needs Revision'
                    AND latestRevision.RevisionVersion = ?
                    AND p.LoanProductId = ?
                    AND p.IsActive = 1
                    AND p.RequiresCollateral = ?
                    AND CAST(? AS DECIMAL(18,2)) BETWEEN p.MinimumAmount AND p.MaximumAmount
                    AND EXISTS (
                        SELECT 1 FROM dbo.BorrowerAccounts ba
                        WHERE ba.BorrowerAccountId = ?
                            AND ba.CustomerId = la.CustomerId
                            AND ba.IsActive = 1
                            AND ba.EmailVerifiedAt IS NOT NULL
                    )
                    AND EXISTS (
                        SELECT 1 FROM dbo.BorrowerProfiles bp
                        INNER JOIN dbo.BorrowerAccounts ba
                            ON ba.BorrowerAccountId = bp.BorrowerAccountId
                        WHERE ba.BorrowerAccountId = ?
                    )
            ");
            $stmt->execute([
                $amount, $purpose,
                $releaseDate === '' ? null : $releaseDate,
                $collateralDescription, $collateralValue, $collateralOwner,
                $income, $expenses,
                $termId,
                $revisionApplicationId, $borrower['customer_id'], $version,
                $productId, $requiresCollateral, $amount,
                $borrower['borrower_account_id'], $borrower['borrower_account_id']
            ]);
            $applicationId = $stmt->fetchColumn();
            $stmt->closeCursor();

            if (!$applicationId) {
                throw new InvalidArgumentException(
                    'Unable to resubmit. Reopen the application and check the product and loan terms.'
                );
            }

            $historyStmt = $conn->prepare("
                INSERT INTO dbo.LoanApplicationHistory
                    (ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
                VALUES (?, 'Needs Revision', 'Pending', 'Borrower resubmitted requested revisions.', SYSDATETIME(), NULL)
            ");
            $historyStmt->execute([$applicationId]);
            $historyStmt->closeCursor();

            $conn->commit();
            header('Location: application-details.php?type=application&id=' . $applicationId, true, 303);
            exit;
        }

        $stmt = $conn->prepare("
            INSERT INTO dbo.LoanApplications
            (
                CustomerId, LoanProductTermId, RequestedAmount, LoanPurpose,
                DesiredReleaseDate, CoMakerCustomerId, CollateralDescription,
                CollateralEstimatedValue, CollateralOwner, ApplicationStatus,
                DeclaredMonthlyIncome, DeclaredMonthlyExpenses
            )
            OUTPUT INSERTED.ApplicationId
            SELECT ?, t.LoanProductTermId, CAST(? AS DECIMAL(18,2)), ?, ?,
                NULL, ?, CAST(? AS DECIMAL(18,2)), ?, 'Pending',
                CAST(? AS DECIMAL(18,2)), CAST(? AS DECIMAL(18,2))
            FROM dbo.LoanProductTerms t
            INNER JOIN dbo.LoanProducts p ON p.LoanProductId = t.LoanProductId
            WHERE t.LoanProductTermId = ?
                AND p.LoanProductId = ?
                AND p.IsActive = 1
                AND p.RequiresCollateral = ?
                AND CAST(? AS DECIMAL(18,2)) BETWEEN p.MinimumAmount AND p.MaximumAmount
                AND EXISTS (
                    SELECT 1 FROM dbo.Customers c
                    WHERE c.CustomerId = ? AND c.IsActive = 1
                )
        ");
        $stmt->execute([
            $borrower['customer_id'], $amount, $purpose,
            $releaseDate === '' ? null : $releaseDate,
            $collateralDescription, $collateralValue, $collateralOwner,
            $income, $expenses, $termId, $productId, $requiresCollateral,
            $amount, $borrower['customer_id']
        ]);
        $applicationId = $stmt->fetchColumn();
        $stmt->closeCursor();

        if (!$applicationId) {
            throw new InvalidArgumentException(
                'Please check the loan amount, term and product availability.'
            );
        }

        $documents = $conn->prepare("
            INSERT INTO dbo.LoanApplicationDocuments
                (ApplicationId, LoanProductDocumentId, DocumentNameSnapshot,
                 IsRequiredSnapshot, ReviewStatus, IsSubmitted)
            SELECT ?, lpd.LoanProductDocumentId, lpd.DocumentName,
                lpd.IsRequired, 'Not Submitted', 0
            FROM dbo.LoanProductDocuments lpd
            INNER JOIN dbo.LoanProductTerms t
                ON t.LoanProductId = lpd.LoanProductId
            WHERE t.LoanProductTermId = ?
        ");
        $documents->execute([$applicationId, $termId]);
        $documents->closeCursor();

        $historyStmt = $conn->prepare("
            INSERT INTO dbo.LoanApplicationHistory
                (ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
            VALUES (?, NULL, 'Pending', 'Borrower submitted through the portal.', SYSDATETIME(), NULL)
        ");
        $historyStmt->execute([$applicationId]);
        $historyStmt->closeCursor();

        $conn->commit();
        $_SESSION['application_message'] =
            'Your loan application was submitted. Application ID: APP-' .
            str_pad((string) $applicationId, 5, '0', STR_PAD_LEFT) . '.';
        header('Location: applications.php', true, 303);
        exit;

    } catch (Throwable $e) {

        if ($conn->inTransaction()) {
            $conn->rollBack();
        }

        $messageType = 'error';

        if ($e instanceof InvalidArgumentException) {
            $message = $e->getMessage();
        } else {
            error_log('Online loan submission failed.');
            $message = 'Unable to submit your application.';
        }
    }
}


?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>Loan Application | Borrower Portal</title>

    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
</head>

<body>

<header class="topbar">
    <h2>Lending System</h2>

    <a href="<?= escape($backUrl) ?>" class="btn-secondary">
        <?= $isRevision ? 'Back to Application' : 'Back to Products' ?>
    </a>
</header>

<main class="page-content" style="max-width: 1000px;">

    <section class="welcome-section">
        <h1><?= $isRevision ? 'Revise Application' : 'Loan Application' ?></h1>
        <p><?= $isRevision
            ? 'Correct the information below and resubmit for review.'
            : 'Complete the information below to apply.' ?></p>
    </section>

    <?php if ($isRevision): ?>
        <section class="profile-card">
            <h2>Revision Instructions</h2>
            <p>Reference No. APP-<?= escape(str_pad((string) ($isApplicationRevision
                ? $revisionApplicationId
                : $revisionId), 5, '0', STR_PAD_LEFT)) ?></p>
            <p style="white-space: pre-wrap; margin-top: 12px;"><?= escape(
                trim((string) ($revision['BorrowerRevisionMessage'] ?? '')) !== ''
                    ? $revision['BorrowerRevisionMessage']
                    : 'Please contact staff for the requested corrections.'
            ) ?></p>
        </section>
    <?php endif; ?>

    <!-- Selected product -->

    <section class="profile-card">

        <h2><?= escape($product['ProductName']) ?></h2>

        <div class="form-grid">

            <div>
                <p>Minimum Amount</p>
                <h3><?= peso($product['MinimumAmount']) ?></h3>
            </div>

            <div>
                <p>Maximum Amount</p>
                <h3><?= peso($product['MaximumAmount']) ?></h3>
            </div>

            <div>
                <p>Interest Method</p>
                <strong>
                    <?= escape($product['InterestMethod']) ?>
                </strong>
            </div>

            <div>
                <p>Service Charge</p>
                <strong>
                    <?= peso($product['ServiceCharge']) ?>
                </strong>
            </div>

        </div>

    </section>

   <form id="applicationForm" method="post"
      action="<?= escape($formAction) ?>">

        <input type="hidden" name="csrf_token"
               value="<?= escape($_SESSION['csrf_token']) ?>">

        <input type="hidden" name="productId"
               value="<?= escape($productId) ?>">

        <?php if ($isRevision): ?>
            <input type="hidden" name="revision_version"
                   value="<?= escape($revision['RevisionVersion']) ?>">
        <?php endif; ?>

        <!-- Loan details -->

        <section class="profile-card">

            <h2>Loan Details</h2>

            <p class="section-description">
                Specify your requested loan amount and term.
            </p>

            <div class="form-grid">

                <div class="form-group">

                    <label for="requestedAmount">
                        Requested Amount (₱) *
                    </label>

                    <input type="number"
                           id="requestedAmount"
                           name="requestedAmount"
                           value="<?= escape($formValues['requestedAmount']) ?>"
                           min="<?= escape($product['MinimumAmount']) ?>"
                           max="<?= escape($product['MaximumAmount']) ?>"
                           step="0.01"
                           required>

                </div>

                <div class="form-group">

                    <label for="loanProductTermId">
                        Loan Term *
                    </label>

                    <select id="loanProductTermId"
                            name="loanProductTermId"
                            required>

                        <option value="">Select term</option>

                        <?php foreach ($terms as $term): ?>

                            <option value="<?= escape($term['LoanProductTermId']) ?>"
                                <?= (string) $term['LoanProductTermId'] === (string) $formValues['loanProductTermId'] ? 'selected' : '' ?>>
                                <?= escape($term['TermMonths']) ?> months
                            </option>

                        <?php endforeach; ?>

                    </select>

                </div>

                <div class="form-group full-width">

                    <label for="loanPurpose">
                        Loan Purpose *
                    </label>

                    <textarea id="loanPurpose"
                              name="loanPurpose"
                              rows="4"
                              maxlength="255"
                              required><?= escape($formValues['loanPurpose']) ?></textarea>

                </div>

                <div class="form-group">

                    <label for="desiredReleaseDate">
                        Desired Release Date
                    </label>

                    <input type="date"
                           id="desiredReleaseDate"
                           name="desiredReleaseDate"
                           value="<?= escape($formValues['desiredReleaseDate']) ?>"
                           min="<?= date('Y-m-d') ?>">

                </div>

            </div>

        </section>

        <section class="profile-card">
            <h2>Financial Information</h2>
            <p class="section-description">Confirm your income for this application. This will not change your profile.</p>
            <div class="form-grid">
                <div class="form-group">
                    <label for="monthlyIncome">Monthly Income (₱) *</label>
                    <input type="number" id="monthlyIncome" name="monthlyIncome"
                           value="<?= escape($formValues['monthlyIncome']) ?>"
                           min="1000" max="10000000" step="0.01" required>
                </div>
                <div class="form-group">
                    <label for="monthlyExpenses">Monthly Living Expenses (₱) *</label>
                    <input type="number" id="monthlyExpenses" name="monthlyExpenses"
                           value="<?= escape($formValues['monthlyExpenses']) ?>"
                           min="0" step="0.01" required aria-describedby="expenseHelp">
                    <small id="expenseHelp">Include food, housing, utilities and transport. Exclude loan repayments.</small>
                </div>
            </div>
        </section>

        <!-- Collateral information -->

        <?php if ($product['RequiresCollateral']): ?>

            <section class="profile-card">

                <h2>Collateral Information</h2>

                <p class="section-description">
                    <?= escape($product['CollateralDescription']) ?>
                </p>

                <div class="form-grid">

                    <div class="form-group full-width">

                        <label for="collateralDescription">
                            Collateral Description *
                        </label>

                        <textarea id="collateralDescription"
                                  name="collateralDescription"
                                  maxlength="255"
                                  required><?= escape($formValues['collateralDescription']) ?></textarea>

                    </div>

                    <div class="form-group">

                        <label for="collateralEstimatedValue">
                            Estimated Value (₱) *
                        </label>

                        <input type="number"
                               id="collateralEstimatedValue"
                               name="collateralEstimatedValue"
                               value="<?= escape($formValues['collateralEstimatedValue']) ?>"
                               min="0"
                               step="0.01"
                               required>

                    </div>

                    <div class="form-group">

                        <label for="collateralOwner">
                            Collateral Owner *
                        </label>

                        <input type="text"
                               id="collateralOwner"
                               name="collateralOwner"
                               value="<?= escape($formValues['collateralOwner']) ?>"
                               maxlength="150"
                               required>

                    </div>

                </div>

            </section>

        <?php endif; ?>

        <!-- Document requirements -->

        <section class="profile-card">

            <h2>Document Requirements</h2>

            <p class="section-description">
                Prepare the following documents for evaluation.
            </p>

            <?php if ($documents): ?>

                <?php foreach ($documents as $document): ?>

                    <p style="margin-bottom: 10px;">
                        <?= escape($document['DocumentName']) ?>
                        —
                        <?= $document['IsRequired']
                            ? 'Required'
                            : 'Optional' ?>
                    </p>

                <?php endforeach; ?>

            <?php else: ?>

                <p>No documents configured.</p>

            <?php endif; ?>

        </section>

        <section class="profile-card">
            <p>
                All applications are subject to identity
                verification, evaluation and approval.
            </p>
        </section>

        <div id="formMessage"
     class="<?= escape($messageType) ?>"
     role="status">
    <?= escape($message) ?>
</div>

        <div class="form-actions">

            <a href="<?= escape($backUrl) ?>" class="btn-secondary">
                Cancel
            </a>

            <button type="submit"
                    class="btn-primary"
                    >
                <?= $isRevision ? 'Resubmit Application' : 'Submit Application' ?>
            </button>

        </div>

    </form>

</main>

<script>
    const form = document.getElementById('applicationForm');
    const submitButton = form.querySelector('button[type="submit"]');
    form.addEventListener('submit', () => { submitButton.disabled = true; });
    window.addEventListener('pageshow', () => { submitButton.disabled = false; });
</script>
</body>
</html>
