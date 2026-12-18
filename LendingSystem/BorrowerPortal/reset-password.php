<?php
require_once __DIR__ . '/config/database.php';

// Match forgot-password.php. This is for local HTTP development only.
ini_set('session.use_strict_mode', '1');
ini_set('session.use_only_cookies', '1');
session_name('BORROWERRESETSESSID');
session_set_cookie_params([
    'lifetime' => 0,
    'path' => '/BorrowerPortal/',
    'secure' => false,
    'httponly' => true,
    'samesite' => 'Lax'
]);
session_start();
header('Cache-Control: no-store');
header('Referrer-Policy: no-referrer');

function escape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

// Keep the raw link token out of subsequent page URLs and form submissions.
// Opening a link does not consume it or change the account password.
if ($_SERVER['REQUEST_METHOD'] === 'GET' && array_key_exists('token', $_GET)) {
    $token = $_GET['token'];
    unset($_SESSION['password_reset_hash'], $_SESSION['password_reset_success']);
    session_regenerate_id(true);
    $_SESSION['reset_csrf'] = bin2hex(random_bytes(32));
    if (is_string($token) && preg_match('/\A[0-9a-f]{64}\z/', $token)) {
        $_SESSION['password_reset_hash'] = hash('sha256', $token);
    }
    header('Location: reset-password.php', true, 303);
    exit;
}

if (empty($_SESSION['reset_csrf'])) {
    $_SESSION['reset_csrf'] = bin2hex(random_bytes(32));
}

$success = !empty($_SESSION['password_reset_success']);
unset($_SESSION['password_reset_success']);
$error = '';
$available = false;
$tokenHash = $_SESSION['password_reset_hash'] ?? null;
$invalidLink = 'This reset link is invalid, expired or already used. Request a new link.';
$conn = null;

if (!$success && is_string($tokenHash) && preg_match('/\A[0-9a-f]{64}\z/', $tokenHash)) {
    try {
        $conn = getConnection();
        // Non-locking lookup before the write transaction. Eligibility is checked again under locks.
        $stmt = $conn->prepare("
            SELECT r.BorrowerAccountId
            FROM dbo.BorrowerPasswordResetTokens r
            INNER JOIN dbo.BorrowerAccounts ba ON ba.BorrowerAccountId = r.BorrowerAccountId
            WHERE r.TokenHash = ? AND r.UsedAt IS NULL
              AND r.ExpiresAt > SYSUTCDATETIME()
              AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
              AND (ba.CustomerId IS NULL OR EXISTS (
                  SELECT 1 FROM dbo.Customers c WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
              ))
        ");
        $stmt->execute([$tokenHash]);
        $accountId = $stmt->fetchColumn();
        $stmt->closeCursor();
        $available = $accountId !== false;

        if (!$available) {
            unset($_SESSION['password_reset_hash']);
            $error = $invalidLink;
        } elseif ($_SERVER['REQUEST_METHOD'] === 'POST') {
            $csrf = $_POST['csrf_token'] ?? null;
            $new = $_POST['new_password'] ?? null;
            $confirm = $_POST['confirm_password'] ?? null;
            if (!is_string($csrf) || !hash_equals($_SESSION['reset_csrf'], $csrf)) {
                http_response_code(400);
                throw new InvalidArgumentException('Invalid request. Refresh the page and try again.');
            }
            foreach ([$new, $confirm] as $password) {
                if (!is_string($password) || !mb_check_encoding($password, 'UTF-8') ||
                    strpos($password, "\0") !== false || strlen($password) > 72) {
                    throw new InvalidArgumentException('Enter valid passwords of no more than 72 UTF-8 bytes.');
                }
            }
            if (mb_strlen($new, 'UTF-8') < 8) {
                throw new InvalidArgumentException('Use at least 8 characters.');
            }
            if ($new !== $confirm) {
                throw new InvalidArgumentException('Passwords do not match.');
            }
            $newHash = password_hash($new, PASSWORD_BCRYPT);
            if (!is_string($newHash)) {
                throw new RuntimeException('Unable to hash password.');
            }

            $conn->beginTransaction();
            // Lock the account first, matching the reset-request issuance lock order.
            $stmt = $conn->prepare("
                SELECT ba.BorrowerAccountId
                FROM dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
                WHERE ba.BorrowerAccountId = ?
                  AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
                  AND (ba.CustomerId IS NULL OR EXISTS (
                      SELECT 1 FROM dbo.Customers c WITH (HOLDLOCK)
                      WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
                  ))
            ");
            $stmt->execute([$accountId]);
            $eligible = $stmt->fetchColumn();
            $stmt->closeCursor();
            if ($eligible === false) {
                throw new DomainException($invalidLink);
            }

            // Consume only a currently valid token. Roll back if any later write fails.
            $stmt = $conn->prepare("
                UPDATE dbo.BorrowerPasswordResetTokens
                SET UsedAt = SYSUTCDATETIME()
                OUTPUT INSERTED.TokenId
                WHERE BorrowerAccountId = ? AND TokenHash = ?
                  AND UsedAt IS NULL AND ExpiresAt > SYSUTCDATETIME()
            ");
            $stmt->execute([$accountId, $tokenHash]);
            $consumed = $stmt->fetchColumn();
            $stmt->closeCursor();
            if ($consumed === false) {
                throw new DomainException($invalidLink);
            }

            $stmt = $conn->prepare("
                UPDATE dbo.BorrowerAccounts SET PasswordHash = ?
                OUTPUT INSERTED.BorrowerAccountId
                WHERE BorrowerAccountId = ?
                  AND IsActive = 1 AND EmailVerifiedAt IS NOT NULL
            ");
            $stmt->execute([$newHash, $accountId]);
            $updated = $stmt->fetchColumn();
            $stmt->closeCursor();
            if ($updated === false) {
                throw new DomainException($invalidLink);
            }

            $stmt = $conn->prepare("
                UPDATE dbo.BorrowerPasswordResetTokens SET UsedAt = SYSUTCDATETIME()
                WHERE BorrowerAccountId = ? AND UsedAt IS NULL
            ");
            $stmt->execute([$accountId]);
            $stmt->closeCursor();
            $conn->commit();

            unset($_SESSION['password_reset_hash']);
            session_regenerate_id(true);
            $_SESSION['reset_csrf'] = bin2hex(random_bytes(32));
            $_SESSION['password_reset_success'] = true;
            header('Location: reset-password.php', true, 303);
            exit;
        }
    } catch (Throwable $e) {
        if ($conn instanceof PDO && $conn->inTransaction()) {
            $conn->rollBack();
        }
        if ($e instanceof DomainException) {
            $available = false;
            unset($_SESSION['password_reset_hash']);
            $error = $invalidLink;
        } elseif ($e instanceof InvalidArgumentException) {
            $error = $e->getMessage();
        } else {
            error_log('Borrower password reset failed.');
            $error = 'Unable to reset your password. Please try again.';
        }
    }
} elseif (!$success) {
    $error = $invalidLink;
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Reset Password | Borrower Portal</title>
    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
    <style>
        body.reset-page { display: block; min-height: 100vh; background: #F6F7F4; }
        .reset-wrap { max-width: 500px; margin: 56px auto; padding: 0 20px; }
        .reset-wrap .profile-card { padding: 28px; background: #fff; border: 1px solid #DFE5DD; border-radius: 12px; }
        .reset-wrap h1 { color: #183D32; margin-bottom: 10px; }
        .reset-wrap .intro { color: #66736B; margin-bottom: 24px; }
        .reset-wrap label { display: block; margin: 14px 0 8px; font-weight: 600; }
        .reset-wrap input[type=password] { width: 100%; box-sizing: border-box; padding: 12px; border: 1px solid #BFCBC3; border-radius: 6px; }
        .reset-wrap .form-actions { margin-top: 22px; display: flex; flex-wrap: wrap; gap: 12px; }
        .reset-wrap .message { margin: 16px 0; padding: 12px; border: 1px solid #DFE5DD; border-radius: 6px; overflow-wrap: anywhere; }
        .reset-wrap .error { color: #B91C1C; }
        .reset-wrap .success { color: #047857; }
    </style>
</head>
<body class="reset-page">
<main class="reset-wrap">
    <section class="profile-card">
        <h1>Reset Password</h1>
        <?php if ($success): ?>
            <p class="message success" role="status">Password reset successfully. Sign in using your new password.</p>
            <div class="form-actions"><a href="login.html" class="btn-primary">Back to Login</a></div>
        <?php else: ?>
            <p class="intro">Choose a new password for your borrower account.</p>
            <?php if ($error !== ''): ?>
                <p class="message error" role="alert"><?= escape($error) ?></p>
            <?php endif; ?>
            <?php if ($available): ?>
                <form method="post" action="reset-password.php">
                    <input type="hidden" name="csrf_token" value="<?= escape($_SESSION['reset_csrf']) ?>">
                    <div class="form-group">
                        <label for="new_password">New Password</label>
                        <input type="password" id="new_password" name="new_password" autocomplete="new-password" minlength="8" maxlength="72" required>
                        <small>Use at least 8 characters, up to 72 UTF-8 bytes.</small>
                    </div>
                    <div class="form-group">
                        <label for="confirm_password">Confirm New Password</label>
                        <input type="password" id="confirm_password" name="confirm_password" autocomplete="new-password" minlength="8" maxlength="72" required>
                    </div>
                    <div class="form-actions">
                        <a href="login.html" class="btn-secondary">Cancel</a>
                        <button type="submit" class="btn-primary">Reset Password</button>
                    </div>
                </form>
            <?php else: ?>
                <div class="form-actions">
                    <a href="forgot-password.php" class="btn-primary">Request New Link</a>
                    <a href="login.html" class="btn-secondary">Back to Login</a>
                </div>
            <?php endif; ?>
        <?php endif; ?>
    </section>
</main>
</body>
</html>
