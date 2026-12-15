
<?php

require_once __DIR__ . '/database.php';

// Start borrower session
function startBorrowerSession(): void
{
    if (session_status() === PHP_SESSION_ACTIVE) {
        return;
    }

    session_name('BORROWERSESSID');

    if (!session_start([
        'use_strict_mode' => 1,
        'use_only_cookies' => 1,
        'cookie_httponly' => true,
        'cookie_samesite' => 'Lax',
        'cookie_path' => '/BorrowerPortal/',
        'cookie_secure' => false
    ])) {
        http_response_code(500);
        exit('Unable to start session.');
    }
}

// Destroy borrower session
function destroyBorrowerSession(): void
{
    startBorrowerSession();

    $_SESSION = [];

    if (ini_get('session.use_cookies')) {
        $params = session_get_cookie_params();

        setcookie(session_name(), '', [
            'expires' => time() - 3600,
            'path' => $params['path'],
            'domain' => $params['domain'],
            'secure' => $params['secure'],
            'httponly' => $params['httponly'],
            'samesite' => 'Lax'
        ]);
    }

    session_destroy();
}

// Reject unauthorized access
function denyBorrowerAccess(bool $json = false): void
{
    destroyBorrowerSession();

    if ($json) {
        http_response_code(401);
        header('Content-Type: application/json');

        echo json_encode([
            'success' => false,
            'message' => 'Please sign in again.'
        ]);
    } else {
        header('Location: /BorrowerPortal/login.html');
    }

    exit;
}

// Require authenticated borrower

function requireBorrower(bool $json = false): array
{
    header('Cache-Control: no-store');

    startBorrowerSession();

    // Check authentication
    if (
        empty($_SESSION['borrower_account_id']) ||
        ($_SESSION['role'] ?? '') !== 'Borrower'
    ) {
        denyBorrowerAccess($json);
    }

    $now = time();

    $loginTime = (int) ($_SESSION['login_time'] ?? 0);

    $lastActivity = (int) (
        $_SESSION['last_activity'] ?? $loginTime
    );

    // Check session expiration
    if (
        $now - $lastActivity >= 1800 ||
        $now - $loginTime >= 28800
    ) {
        denyBorrowerAccess($json);
    }

    try {

        $conn = getConnection();

        $stmt = $conn->prepare("
            SELECT
                ba.BorrowerAccountId,
                ba.CustomerId,
                ba.Email,
                COALESCE(c.FirstName, ba.FirstName) AS FirstName,
                COALESCE(c.MiddleName, ba.MiddleName) AS MiddleName,
                COALESCE(c.LastName, ba.LastName) AS LastName,
                COALESCE(c.ContactNumber, ba.ContactNumber)
                    AS ContactNumber,
                ba.EmailVerifiedAt
            FROM dbo.BorrowerAccounts ba
            LEFT JOIN dbo.Customers c
                ON ba.CustomerId = c.CustomerId
            WHERE ba.BorrowerAccountId = ?
                AND ba.IsActive = 1
                AND ba.EmailVerifiedAt IS NOT NULL
                AND (
                    ba.CustomerId IS NULL
                    OR c.IsActive = 1
                )
        ");

        $stmt->execute([
            $_SESSION['borrower_account_id']
        ]);

        $borrower = $stmt->fetch(PDO::FETCH_ASSOC);

        if (!$borrower) {
            denyBorrowerAccess($json);
        }

        $customerId = $borrower['CustomerId'] === null
            ? null
            : (int) $borrower['CustomerId'];

        // Refresh session information
        $_SESSION['customer_id'] = $customerId;
        $_SESSION['last_activity'] = $now;
        $fullName = trim(implode(' ', array_filter([
            $borrower['FirstName'], $borrower['MiddleName'], $borrower['LastName']
        ], static function ($part) { return trim((string) $part) !== ''; })));
        $_SESSION['full_name'] = $fullName;
        $_SESSION['email'] = $borrower['Email'];

        if (empty($_SESSION['csrf_token'])) {
            $_SESSION['csrf_token'] =
                bin2hex(random_bytes(32));
        }

        return [
            'borrower_account_id' =>
                (int) $borrower['BorrowerAccountId'],

            'customer_id' => $customerId,

            'first_name' => $borrower['FirstName'],
            'middle_name' => $borrower['MiddleName'],
            'last_name' => $borrower['LastName'],
            'full_name' => $fullName,

            'email' => $borrower['Email'],

            'contact_number' => $borrower['ContactNumber'],

            'email_verified' => true,

            'is_customer_linked' => $customerId !== null
        ];

    } catch (PDOException $e) {

        error_log('Borrower authorization error.');

        http_response_code(503);

        if ($json) {
            header('Content-Type: application/json');

            echo json_encode([
                'success' => false,
                'message' => 'Service temporarily unavailable.'
            ]);
        } else {
            echo 'Service temporarily unavailable.';
        }

        exit;
    }
}
