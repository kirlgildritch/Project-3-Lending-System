
<?php

header('Content-Type: application/json; charset=utf-8');
header('Cache-Control: no-store');

require_once __DIR__ . '/../config/database.php';

function respond($success, $message, $status = 200)
{
    http_response_code($status);

    echo json_encode([
        'success' => $success,
        'message' => $message
    ]);

    exit;
}

// Accept POST requests only
if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    header('Allow: POST');
    respond(false, 'Method not allowed.', 405);
}

if (stripos($_SERVER['CONTENT_TYPE'] ?? '', 'application/json') !== 0) {
    respond(false, 'Invalid content type.', 415);
}

$data = json_decode(
    file_get_contents('php://input', false, null, 0, 16385),
    true
);

if (!is_array($data) ||
    !isset($data['email'], $data['password']) ||
    !is_string($data['email']) ||
    !is_string($data['password'])) {
    respond(false, 'Please complete all fields.', 400);
}

$email = strtolower(trim($data['email']));
$password = $data['password'];

if (!filter_var($email, FILTER_VALIDATE_EMAIL) ||
    strlen($email) > 254 ||
    strlen($password) === 0 ||
    strlen($password) > 72 ||
    strpos($password, "\0") !== false) {
    respond(false, 'Invalid email or password.', 400);
}

try {

    $conn = getConnection();

    // Retrieve borrower account
    $sql = "
    SELECT
        ba.BorrowerAccountId,
        ba.CustomerId,
        ba.Email,
        ba.PasswordHash,
        ba.EmailVerifiedAt,
        ba.IsActive AS AccountIsActive,
        COALESCE(c.FirstName, ba.FirstName) AS FirstName,
        COALESCE(c.MiddleName, ba.MiddleName) AS MiddleName,
        COALESCE(c.LastName, ba.LastName) AS LastName,
        c.IsActive AS CustomerIsActive
    FROM dbo.BorrowerAccounts ba
    LEFT JOIN dbo.Customers c
        ON ba.CustomerId = c.CustomerId
    WHERE ba.Email = ?
";

    $stmt = $conn->prepare($sql);
    $stmt->execute([$email]);

    $borrower = $stmt->fetch(PDO::FETCH_ASSOC);

    // Verify password
    if (!$borrower ||
        !password_verify($password, $borrower['PasswordHash'])) {
        respond(false, 'Invalid email or password.', 401);
    }

    // Check account status
  // Check account status
if (!(bool) $borrower['AccountIsActive'] ||
    ($borrower['CustomerId'] !== null &&
     !(bool) $borrower['CustomerIsActive'])) {

    respond(false, 'Your account is not active.', 403);
}

// Check email verification
if ($borrower['EmailVerifiedAt'] === null) {
    respond(
        false,
        'Please verify your email address before signing in.',
        403
    );
}
    // Update last login
    $stmt = $conn->prepare("
        UPDATE dbo.BorrowerAccounts
        SET LastLoginAt = SYSDATETIME()
        WHERE BorrowerAccountId = ?
    ");

    $stmt->execute([
        $borrower['BorrowerAccountId']
    ]);

    // Start secure borrower session
    session_name('BORROWERSESSID');

    if (!session_start([
        'use_strict_mode' => 1,
        'use_only_cookies' => 1,
        'cookie_httponly' => true,
        'cookie_samesite' => 'Lax',
        'cookie_path' => '/BorrowerPortal/',
        'cookie_secure' => false
    ])) {
        respond(false, 'Unable to start session.', 500);
    }

    if (!session_regenerate_id(true)) {
        respond(false, 'Unable to start session.', 500);
    }

    $fullName = trim(implode(' ', array_filter([
        $borrower['FirstName'], $borrower['MiddleName'], $borrower['LastName']
    ], static function ($part) { return trim((string) $part) !== ''; })));

    $_SESSION = [
        'borrower_account_id' => (int) $borrower['BorrowerAccountId'],
        'customer_id' => $borrower['CustomerId'] === null
    ? null
    : (int) $borrower['CustomerId'],
        'full_name' => $fullName,
        'email' => $borrower['Email'],
        'role' => 'Borrower',
        'login_time' => time()
    ];

    session_write_close();

    respond(true, 'Login successful.');

} catch (PDOException $e) {

    error_log('Borrower login error: ' . $e->getCode());

    respond(false, 'Login failed. Please try again.', 500);
}
