
<?php

header('Content-Type: application/json; charset=utf-8');
header('Cache-Control: no-store');

require_once __DIR__ . '/../config/database.php';
require_once __DIR__ . '/../config/mailer.php';

ini_set('display_errors', '0');
function respond($success, $message, $status = 200)
{
    http_response_code($status);

    echo json_encode([
        'success' => $success,
        'message' => $message
    ]);

    exit;
}

if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    header('Allow: POST');
    respond(false, 'Method not allowed.', 405);
}

$contentType = $_SERVER['CONTENT_TYPE'] ?? '';

if (strtolower(trim(explode(';', $contentType)[0]))
    !== 'application/json') {
    respond(false, 'Invalid content type.', 415);
}

$body = file_get_contents(
    'php://input', false, null, 0, 16385
);

if ($body === false || strlen($body) > 16384) {
    respond(false, 'Invalid request.', 400);
}

$data = json_decode($body, true);

$requiredFields = [
    'firstName',
    'lastName',
    'contactNumber',
    'email',
    'password',
    'confirmPassword'
];

if (!is_array($data)) {
    respond(false, 'Invalid registration data.', 400);
}

foreach ($requiredFields as $field) {
    if (!isset($data[$field]) ||
        !is_string($data[$field])) {
        respond(false, 'Please complete all fields.', 400);
    }
}

if (array_key_exists('middleName', $data) && !is_string($data['middleName'])) {
    respond(false, 'Invalid middle name.', 400);
}

$firstName = trim($data['firstName']);
$middleName = isset($data['middleName']) && is_string($data['middleName'])
    ? trim($data['middleName']) : '';
$lastName = trim($data['lastName']);
$contactNumber = trim($data['contactNumber']);
$email = strtolower(trim($data['email']));
$password = $data['password'];
$confirmPassword = $data['confirmPassword'];

// Validate the same name parts and limits used by the desktop application.
$validNamePart = static function (string $value): bool {
    return mb_strlen($value, 'UTF-8') <= 75 &&
        preg_match('/\p{L}/u', $value) === 1 &&
        preg_match("/^[\\p{L}\\p{M} .’'-]+$/u", $value) === 1;
};

$fullNameLength = mb_strlen(
    trim(implode(' ', array_filter([$firstName, $middleName, $lastName], 'strlen'))),
    'UTF-8'
);

if (!$validNamePart($firstName) ||
    ($middleName !== '' && !$validNamePart($middleName)) ||
    !$validNamePart($lastName) || $fullNameLength > 150) {
    respond(false, 'Please enter valid first and last names; middle name is optional.', 400);
}

if (!preg_match('/^09[0-9]{9}$/D', $contactNumber)) {
    respond(false, 'Invalid contact number.', 400);
}

if (!filter_var($email, FILTER_VALIDATE_EMAIL) ||
    strlen($email) > 254) {
    respond(false, 'Invalid email address.', 400);
}

if (mb_strlen($password, 'UTF-8') < 8 ||
    strlen($password) > 72 ||
    strpos($password, "\0") !== false) {
    respond(false, 'Invalid password length.', 400);
}

if ($password !== $confirmPassword) {
    respond(false, 'Passwords do not match.', 400);
}

$message = 'If your email is available, a verification email will be sent. Please check your inbox.';

$conn = null;

try {
    $conn = getConnection();

    $passwordHash = password_hash(
        $password,
        PASSWORD_DEFAULT
    );

    // Generate verification token
    $token = bin2hex(random_bytes(32));
    $tokenHash = hash('sha256', $token);

    $conn->beginTransaction();

    // Create borrower account
    $sql = "
        INSERT INTO dbo.BorrowerAccounts
        (
            CustomerId,
            FirstName,
            MiddleName,
            LastName,
            ContactNumber,
            Email,
            PasswordHash,
            IsActive,
            EmailVerifiedAt
        )
        OUTPUT INSERTED.BorrowerAccountId
        VALUES
        (
            NULL, ?, ?, ?, ?, ?, ?, 1, NULL
        )
    ";

    $stmt = $conn->prepare($sql);

    $stmt->execute([
        $firstName,
        $middleName === '' ? null : $middleName,
        $lastName,
        $contactNumber,
        $email,
        $passwordHash
    ]);

    $accountId = $stmt->fetchColumn();
    $stmt->closeCursor();

    if (!$accountId) {
        throw new RuntimeException(
            'Account creation failed.'
        );
    }

    // Store verification token hash
    $stmt = $conn->prepare("
        INSERT INTO dbo.BorrowerEmailVerificationTokens
        (
            BorrowerAccountId,
            TokenHash,
            ExpiresAt
        )
        VALUES
        (
            ?, ?,
            DATEADD(MINUTE, 30, SYSUTCDATETIME())
        )
    ");

    $stmt->execute([
        $accountId,
        $tokenHash
    ]);

    $stmt->closeCursor();

    $conn->commit();

    // Send verification email
    if (!sendVerificationEmail($email, $token)) {
        error_log('Verification email delivery failed.');
    }

    respond(true, $message);

} catch (Throwable $e) {

    if ($conn && $conn->inTransaction()) {
        $conn->rollBack();
    }

    if ($e instanceof PDOException) {
        $errorCode = (int) ($e->errorInfo[1] ?? 0);

        if (in_array($errorCode, [2601, 2627], true)) {
            respond(true, $message);
        }
    }

    error_log('Borrower registration failed.');

    respond(
        false,
        'Registration failed. Please try again.',
        500
    );
}
