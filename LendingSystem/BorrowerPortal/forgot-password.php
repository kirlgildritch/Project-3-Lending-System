<?php

require_once __DIR__ . '/config/database.php';

// Separate session from the authenticated borrower session.
ini_set('session.use_strict_mode', '1');
ini_set('session.use_only_cookies', '1');
session_name('BORROWERRESETSESSID');
session_set_cookie_params([
    'lifetime' => 0,
    'path' => '/BorrowerPortal/',
    'secure' => false, // Local HTTP development only; require HTTPS in production.
    'httponly' => true,
    'samesite' => 'Lax'
]);
session_start();
header('Cache-Control: no-store');
header('Referrer-Policy: no-referrer');

if (empty($_SESSION['reset_csrf'])) {
    $_SESSION['reset_csrf'] = bin2hex(random_bytes(32));
}

function escape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

$error = '';
$email = '';
$notice = $_SESSION['reset_notice'] ?? '';
unset($_SESSION['reset_notice']);

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $csrf = $_POST['csrf_token'] ?? '';
    $input = $_POST['email'] ?? '';

    if (!is_string($csrf) || !hash_equals($_SESSION['reset_csrf'], $csrf)) {
        http_response_code(400);
        $error = 'Invalid request. Refresh the page and try again.';
    } elseif (!is_string($input) || strlen($input) > 254 ||
        !filter_var(trim($input), FILTER_VALIDATE_EMAIL)) {
        $error = 'Please enter a valid email address.';
    } else {
        $email = strtolower(trim($input));
        $generic = 'If an eligible account exists, a password reset link will be sent to the registered email address.';
        $lastRequest = (int) ($_SESSION['reset_last_request'] ?? 0);

        if (time() - $lastRequest >= 60) {
            $_SESSION['reset_last_request'] = time();
            $conn = null;
            $recipient = null;
            $token = null;

            try {
                $conn = getConnection();
                $conn->beginTransaction();

                // Serialize issuance for this account, including concurrent requests.
                $stmt = $conn->prepare("
                    SELECT ba.BorrowerAccountId, ba.Email
                    FROM dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
                    WHERE ba.Email = ?
                      AND ba.IsActive = 1
                      AND ba.EmailVerifiedAt IS NOT NULL
                      AND (ba.CustomerId IS NULL OR EXISTS (
                          SELECT 1 FROM dbo.Customers c
                          WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
                      ))
                ");
                $stmt->execute([$email]);
                $account = $stmt->fetch(PDO::FETCH_ASSOC);
                $stmt->closeCursor();

                if ($account) {
                    $stmt = $conn->prepare("
                        SELECT COUNT(*) AS RequestsInHour,
                               COALESCE(SUM(CASE WHEN CreatedAt >= DATEADD(SECOND, -60, SYSUTCDATETIME())
                                                 THEN 1 ELSE 0 END), 0) AS RecentRequests
                        FROM dbo.BorrowerPasswordResetTokens
                        WHERE BorrowerAccountId = ?
                          AND CreatedAt >= DATEADD(HOUR, -1, SYSUTCDATETIME())
                    ");
                    $stmt->execute([$account['BorrowerAccountId']]);
                    $limits = $stmt->fetch(PDO::FETCH_ASSOC);
                    $stmt->closeCursor();

                    if ((int) $limits['RequestsInHour'] < 5 && (int) $limits['RecentRequests'] === 0) {
                        $token = bin2hex(random_bytes(32));
                        $stmt = $conn->prepare("
                            INSERT INTO dbo.BorrowerPasswordResetTokens
                                (BorrowerAccountId, TokenHash, ExpiresAt)
                            VALUES (?, ?, DATEADD(MINUTE, 30, SYSUTCDATETIME()))
                        ");
                        $stmt->execute([$account['BorrowerAccountId'], hash('sha256', $token)]);
                        $stmt->closeCursor();
                        $recipient = $account['Email'];
                    }
                }

                $conn->commit();

                // Send only after the token has been committed successfully.
                if ($token !== null && is_string($recipient) &&
                    filter_var($recipient, FILTER_VALIDATE_EMAIL)) {
                    $link = 'http://localhost/BorrowerPortal/reset-password.php?token=' . rawurlencode($token);
                    $body = "A password reset was requested for your borrower account.\n\n"
                        . "Open this link to choose a new password:\n" . $link . "\n\n"
                        . "This link expires in 30 minutes. If you did not request this, ignore this email.\n";
                    if (!mail($recipient, 'Borrower Portal - Password Reset', $body,
                        "From: noreply@lending.test\r\nContent-Type: text/plain; charset=UTF-8")) {
                        error_log('Borrower password reset email delivery failed.');
                    }
                }
            } catch (Throwable $e) {
                if ($conn instanceof PDO && $conn->inTransaction()) {
                    $conn->rollBack();
                }
                error_log('Borrower password reset request failed.');
            }
        }

        // Identical response for eligible, unknown, disabled and throttled accounts.
        $_SESSION['reset_notice'] = $generic;
        header('Location: forgot-password.php', true, 303);
        exit;
    }
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Forgot Password | Borrower Portal</title>
    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <style>
        body.reset-page { display: block; min-height: 100vh; background: #F6F7F4; }
        .reset-wrap { max-width: 500px; margin: 56px auto; padding: 0 20px; }
        .reset-wrap .profile-card { padding: 28px; background: #fff; border: 1px solid #DFE5DD; border-radius: 12px; }
        .reset-wrap h1 { color: #183D32; margin-bottom: 10px; }
        .reset-wrap .intro { color: #66736B; margin-bottom: 24px; }
        .reset-wrap label { display: block; margin-bottom: 8px; font-weight: 600; }
        .reset-wrap input[type=email] { width: 100%; box-sizing: border-box; padding: 12px; border: 1px solid #BFCBC3; border-radius: 6px; }
        .reset-wrap .form-actions { margin-top: 22px; display: flex; flex-wrap: wrap; gap: 12px; }
        .reset-wrap .message { margin: 16px 0; padding: 12px; border: 1px solid #DFE5DD; border-radius: 6px; overflow-wrap: anywhere; }
        .reset-wrap .error { color: #B91C1C; }
    </style>
</head>
<body class="reset-page">
    <main class="reset-wrap">
        <section class="profile-card">
            <h1>Forgot Password</h1>
            <p class="intro">Enter your registered email to request a password reset link.</p>
            <?php if ($notice !== ''): ?>
                <p class="message" role="status"><?= escape($notice) ?></p>
            <?php endif; ?>
            <?php if ($error !== ''): ?>
                <p class="message error" role="alert"><?= escape($error) ?></p>
            <?php endif; ?>
            <form method="post" action="forgot-password.php">
                <input type="hidden" name="csrf_token" value="<?= escape($_SESSION['reset_csrf']) ?>">
                <div class="form-group">
                    <label for="email">Email Address</label>
                    <input id="email" name="email" type="email" autocomplete="email" maxlength="254" value="<?= escape($email) ?>" required>
                </div>
                <div class="form-actions">
                    <a href="login.html" class="btn-secondary">Back to Login</a>
                    <button type="submit" class="btn-primary">Send Reset Link</button>
                </div>
            </form>
        </section>
    </main>
</body>
</html>
