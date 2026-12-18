
<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

$message = $_SESSION['profile_message'] ?? '';
$messageType = $message !== '' ? 'success' : '';

unset($_SESSION['profile_message']);

if ($_SERVER['REQUEST_METHOD'] === 'POST') {

    $conn = null;

    try {

        // Validate CSRF token
        $csrfToken = $_POST['csrf_token'] ?? '';

        if (!is_string($csrfToken) ||
            !hash_equals($_SESSION['csrf_token'], $csrfToken)) {

            throw new InvalidArgumentException(
                'Invalid request. Please refresh the page.'
            );
        }

        // Read form values
        $fields = [
            'address',
            'employmentStatus',
            'employerName',
            'occupation',
            'monthlyIncome',
            'employmentStartDate'
        ];

        $values = [];

        foreach ($fields as $field) {

            $value = $_POST[$field] ?? '';

            if (!is_string($value) ||
                !mb_check_encoding($value, 'UTF-8')) {

                throw new InvalidArgumentException(
                    'Invalid form data.'
                );
            }

            $values[$field] = trim($value);
        }

        $address = $values['address'];
        $employmentStatus = $values['employmentStatus'];
        $employerName = $values['employerName'];
        $occupation = $values['occupation'];
        $monthlyIncome = $values['monthlyIncome'];
        $employmentStartDate = $values['employmentStartDate'];

        // Validate text lengths
        $lengths = [
            'address' => 150,
            'employerName' => 150,
            'occupation' => 100
        ];

        foreach ($lengths as $field => $limit) {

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

        if ($address === '') {
            throw new InvalidArgumentException(
                'Residential address is required.'
            );
        }

        $allowedStatuses = [
            'Employed',
            'Self-Employed',
            'Unemployed',
            'Retired',
            'Student'
        ];

        if (!in_array(
            $employmentStatus,
            $allowedStatuses,
            true
        )) {
            throw new InvalidArgumentException(
                'Please select a valid employment status.'
            );
        }

        // Validate monthly income
        if ($monthlyIncome !== '' &&
            !preg_match(
                '/^[0-9]{1,16}(\.[0-9]{1,2})?$/D',
                $monthlyIncome
            )) {

            throw new InvalidArgumentException(
                'Please enter a valid monthly income.'
            );
        }

        // Validate employment date
        if ($employmentStartDate !== '') {

            $date = DateTime::createFromFormat(
                '!Y-m-d',
                $employmentStartDate
            );

            if (!$date ||
                $date->format('Y-m-d') !== $employmentStartDate ||
                $employmentStartDate > date('Y-m-d')) {

                throw new InvalidArgumentException(
                    'Invalid employment start date.'
                );
            }
        }

        $conn = getConnection();
        $conn->beginTransaction();

        $accountId = $borrower['borrower_account_id'];

        // Check whether profile already exists
        $stmt = $conn->prepare("
            SELECT 1
            FROM dbo.BorrowerProfiles WITH (UPDLOCK, HOLDLOCK)
            WHERE BorrowerAccountId = ?
        ");

        $stmt->execute([$accountId]);

        $exists = (bool) $stmt->fetchColumn();
        $stmt->closeCursor();

        if ($exists) {

            $sql = "
                UPDATE dbo.BorrowerProfiles
                SET Address = ?,
                    EmploymentStatus = ?,
                    EmployerName = ?,
                    Occupation = ?,
                    MonthlyIncome = ?,
                    EmploymentStartDate = ?,
                    UpdatedAt = SYSDATETIME()
                WHERE BorrowerAccountId = ?
            ";

        } else {

            $sql = "
                INSERT INTO dbo.BorrowerProfiles
                (
                    Address,
                    EmploymentStatus,
                    EmployerName,
                    Occupation,
                    MonthlyIncome,
                    EmploymentStartDate,
                    BorrowerAccountId
                )
                VALUES (?, ?, ?, ?, ?, ?, ?)
            ";
        }

        $stmt = $conn->prepare($sql);

        $stmt->execute([
            $address,
            $employmentStatus,
            $employerName === '' ? null : $employerName,
            $occupation === '' ? null : $occupation,
            $monthlyIncome === '' ? null : $monthlyIncome,
            $employmentStartDate === '' ? null : $employmentStartDate,
            $accountId
        ]);

        $stmt->closeCursor();

        $conn->commit();

        $_SESSION['profile_message'] =
            'Your profile has been saved successfully.';

        header('Location: profile.php', true, 303);
        exit;

    } catch (Throwable $e) {

        if ($conn && $conn->inTransaction()) {
            $conn->rollBack();
        }

        $messageType = 'error';

        if ($e instanceof InvalidArgumentException) {
            $message = $e->getMessage();
        } else {
            error_log('Borrower profile saving failed.');
            $message = 'Unable to save your profile.';
        }
    }
}


try {
    $conn = getConnection();

    $stmt = $conn->prepare("
        SELECT
            Address,
            EmploymentStatus,
            EmployerName,
            Occupation,
            MonthlyIncome,
            CONVERT(VARCHAR(10), EmploymentStartDate, 23)
                AS EmploymentStartDate
        FROM dbo.BorrowerProfiles
        WHERE BorrowerAccountId = ?
    ");

    $stmt->execute([
        $borrower['borrower_account_id']
    ]);

    $profile = $stmt->fetch(PDO::FETCH_ASSOC) ?: [];

} catch (PDOException $e) {
    error_log('Borrower profile loading failed.');
    http_response_code(503);
    exit('Unable to load your profile.');
}

function escape($value): string
{
    return htmlspecialchars(
        (string) ($value ?? ''),
        ENT_QUOTES,
        'UTF-8'
    );
}

?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>My Profile | Borrower Portal</title>

    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
</head>
<body>

    <?php require __DIR__ . '/includes/sidebar.php'; ?>
    <main class="main-content">

        <header class="topbar">
            <h2>My Profile</h2>
        </header>

        <div class="page-content">

            <section class="welcome-section">
           
                <p>Manage your borrower information.</p>
            </section>

            <form id="profileForm"
                  method="post"
                  action="profile.php">

                <input type="hidden"
                       name="csrf_token"
                       value="<?= escape($_SESSION['csrf_token']) ?>">

                <!-- Personal Information -->

                <section class="profile-card">

                    <h2>Personal Information</h2>

                    <p class="section-description">
                        Your personal and contact details.
                    </p>

                    <div class="form-grid">

                        <div class="form-group">
                            <label for="firstName">First Name</label>

                            <input type="text"
                                   id="firstName"
                                   value="<?= escape($borrower['first_name']) ?>"
                                   readonly>
                        </div>

                        <div class="form-group">
                            <label for="middleName">Middle Name</label>
                            <input type="text" id="middleName"
                                   value="<?= escape($borrower['middle_name']) ?>" readonly>
                        </div>

                        <div class="form-group">
                            <label for="lastName">Last Name</label>
                            <input type="text" id="lastName"
                                   value="<?= escape($borrower['last_name']) ?>" readonly>
                        </div>

                        <div class="form-group">
                            <label for="contactNumber">
                                Contact Number
                            </label>

                            <input type="text"
                                   id="contactNumber"
                                   value="<?= escape($borrower['contact_number']) ?>"
                                   readonly>
                        </div>

                        <div class="form-group full-width">
                            <label for="email">Email Address</label>

                            <input type="email"
                                   id="email"
                                   value="<?= escape($borrower['email']) ?>"
                                   readonly>
                        </div>

                        <div class="form-group full-width">
                            <label for="address">
                                Residential Address *
                            </label>

                            <textarea id="address"
                                      name="address"
                                      maxlength="150"
                                      rows="3"
                                      required><?= escape($profile['Address'] ?? '') ?></textarea>
                        </div>

                    </div>

                </section>

                <!-- Employment Information -->

                <section class="profile-card">

                    <h2>Employment Information</h2>

                    <p class="section-description">
                        Provide your current employment details.
                    </p>

                    <div class="form-grid">

                        <div class="form-group">
                            <label for="employmentStatus">
                                Employment Status *
                            </label>

                            <select id="employmentStatus"
                                    name="employmentStatus"
                                    required>

                                <option value="">Select status</option>

                                <?php

                                $statuses = [
                                    'Employed',
                                    'Self-Employed',
                                    'Unemployed',
                                    'Retired',
                                    'Student'
                                ];

                                foreach ($statuses as $status):

                                ?>

                                    <option
                                        value="<?= escape($status) ?>"
                                        <?= ($profile['EmploymentStatus'] ?? '') === $status
                                            ? 'selected' : '' ?>>

                                        <?= escape($status) ?>

                                    </option>

                                <?php endforeach; ?>

                            </select>
                        </div>

                        <div class="form-group">
                            <label for="occupation">Occupation</label>

                            <input type="text"
                                   id="occupation"
                                   name="occupation"
                                   maxlength="100"
                                   value="<?= escape($profile['Occupation'] ?? '') ?>">
                        </div>

                        <div class="form-group">
                            <label for="employerName">
                                Employer / Business Name
                            </label>

                            <input type="text"
                                   id="employerName"
                                   name="employerName"
                                   maxlength="150"
                                   value="<?= escape($profile['EmployerName'] ?? '') ?>">
                        </div>

                        <div class="form-group">
                            <label for="employmentStartDate">
                                Employment Start Date
                            </label>

                            <input type="date"
                                   id="employmentStartDate"
                                   name="employmentStartDate"
                                   max="<?= date('Y-m-d') ?>"
                                   value="<?= escape($profile['EmploymentStartDate'] ?? '') ?>">
                        </div>

                    </div>

                </section>

                <!-- Financial Information -->

                <section class="profile-card">

                    <h2>Financial Information</h2>

                    <p class="section-description">
                        Provide your current income information.
                    </p>

                    <div class="form-grid">

                        <div class="form-group">
                            <label for="monthlyIncome">
                                Monthly Income (₱)
                            </label>

                            <input type="number"
                                   id="monthlyIncome"
                                   name="monthlyIncome"
                                   min="0"
                                   step="0.01"
                                   value="<?= escape($profile['MonthlyIncome'] ?? '') ?>">
                        </div>

                    </div>

                </section>

                <div id="formMessage"
                    class="<?= escape($messageType) ?>"
                    role="status">
                    <?= escape($message) ?>
                </div>

                <div class="form-actions">

                    <a href="dashboard.php" class="btn-secondary">
                        Cancel
                    </a>

                    <button type="submit"
                            class="btn-primary"
                            >
                        Save Changes
                    </button>

                </div>

            </form>

        </div>

    </main>

</body>
</html>
