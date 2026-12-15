<?php
require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();
header('Cache-Control: no-store');

function escape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

$conn = null;
$message = $_SESSION['password_change_message'] ?? '';
$messageType = $message !== '' ? 'success' : '';
unset($_SESSION['password_change_message']);

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    try {
        $csrf = $_POST['csrf_token'] ?? null;
        if (!is_string($csrf) || !hash_equals($_SESSION['csrf_token'], $csrf)) {
            throw new InvalidArgumentException('Invalid request. Refresh the page and try again.');
        }

        $current = $_POST['current_password'] ?? null;
        $new = $_POST['new_password'] ?? null;
        $confirm = $_POST['confirm_password'] ?? null;

        foreach ([$current, $new, $confirm] as $password) {
            if (!is_string($password) || !mb_check_encoding($password, 'UTF-8') ||
                strpos($password, "\0") !== false || strlen($password) > 72) {
                throw new InvalidArgumentException('Enter valid passwords of no more than 72 bytes.');
            }
        }

        if ($current === '' || mb_strlen($new, 'UTF-8') < 8) {
            throw new InvalidArgumentException('Enter your current password and a new password of at least 8 characters.');
        }
        if ($new !== $confirm) {
            throw new InvalidArgumentException('New passwords do not match.');
        }
        if ($current === $new) {
            throw new InvalidArgumentException('Choose a password different from your current password.');
        }

        // Basic per-session throttling. Production also needs account-level throttling.
        $now = time();
        $attempts = $_SESSION['password_change_attempts'] ?? [];
        $attempts = array_values(array_filter($attempts, static function ($t) use ($now) {
            return is_int($t) && $t > $now - 900;
        }));
        if (count($attempts) >= 5) {
            throw new InvalidArgumentException('Too many attempts. Please try again in 15 minutes.');
        }
        $attempts[] = $now;
        $_SESSION['password_change_attempts'] = $attempts;

        $conn = getConnection();
        $stmt = $conn->prepare("
            SELECT ba.PasswordHash
            FROM dbo.BorrowerAccounts ba
            WHERE ba.BorrowerAccountId = ?
                AND ba.IsActive = 1
                AND ba.EmailVerifiedAt IS NOT NULL
                AND (ba.CustomerId IS NULL OR EXISTS (
                    SELECT 1 FROM dbo.Customers c
                    WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
                ))
        ");
        $stmt->execute([$borrower['borrower_account_id']]);
        $oldHash = $stmt->fetchColumn();
        $stmt->closeCursor();

        if (!is_string($oldHash) || !password_verify($current, $oldHash)) {
            throw new InvalidArgumentException('Current password is incorrect.');
        }
        if (password_verify($new, $oldHash)) {
            throw new InvalidArgumentException('Choose a password different from your current password.');
        }

        $newHash = password_hash($new, PASSWORD_BCRYPT);
        if (!is_string($newHash)) {
            throw new RuntimeException('Unable to hash password.');
        }

        // Compare the old hash case-sensitively to prevent concurrent changes
        // from overwriting each other. Check account eligibility again at write time.
        $conn->beginTransaction();
        $stmt = $conn->prepare("
            UPDATE ba
            SET PasswordHash = ?
            OUTPUT INSERTED.BorrowerAccountId
            FROM dbo.BorrowerAccounts ba
            WHERE ba.BorrowerAccountId = ?
                AND ba.PasswordHash COLLATE Latin1_General_100_BIN2 = ?
                AND ba.IsActive = 1
                AND ba.EmailVerifiedAt IS NOT NULL
                AND (ba.CustomerId IS NULL OR EXISTS (
                    SELECT 1 FROM dbo.Customers c
                    WHERE c.CustomerId = ba.CustomerId AND c.IsActive = 1
                ))
        ");
        $stmt->execute([$newHash, $borrower['borrower_account_id'], $oldHash]);
        $updated = $stmt->fetchColumn();
        $stmt->closeCursor();

        if (!$updated) {
            throw new InvalidArgumentException('Your account changed. Sign in again and retry.');
        }

        // Revoke previously issued password reset links atomically.
        $stmt = $conn->prepare("
            UPDATE dbo.BorrowerPasswordResetTokens
            SET UsedAt = SYSUTCDATETIME()
            WHERE BorrowerAccountId = ? AND UsedAt IS NULL
        ");
        $stmt->execute([$borrower['borrower_account_id']]);
        $stmt->closeCursor();
        $conn->commit();

        unset($_SESSION['password_change_attempts']);
        session_regenerate_id(true);
        $_SESSION['csrf_token'] = bin2hex(random_bytes(32));
        $_SESSION['password_change_message'] = 'Password changed successfully.';
        header('Location: change-password.php', true, 303);
        exit;

    } catch (InvalidArgumentException $e) {
        if ($conn instanceof PDO && $conn->inTransaction()) {
            $conn->rollBack();
        }
        $message = $e->getMessage();
        $messageType = 'error';
    } catch (Throwable $e) {
        if ($conn instanceof PDO && $conn->inTransaction()) {
            $conn->rollBack();
        }
        error_log('Borrower password change failed.');
        $message = 'Unable to change your password. Please try again.';
        $messageType = 'error';
    }
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Change Password | Borrower Portal</title>
    <link rel="stylesheet" href="css/dashboard.css">
    <link rel="stylesheet" href="css/profile.css">
</head>
<body>
    <?php require __DIR__ . '/includes/sidebar.php'; ?>
    <main class="main-content">
        <header class="topbar">
            <h2>Change Password</h2>
        </header>
        <div class="page-content">
            <section class="welcome-section">
                <h1>Change Password</h1>
                <p>Keep your borrower account secure.</p>
            </section>
            <section class="profile-card" style="max-width: 680px;">
                <h2>Account Security</h2>
                <p class="section-description">Enter your current password to choose a new one.</p>
                <?php if ($message !== ''): ?>
                    <p role="status" style="margin: 16px 0; color: <?= $messageType === 'success' ? '#047857' : '#B91C1C' ?>;">
                        <?= escape($message) ?>
                    </p>
                <?php endif; ?>
                <form method="post" action="change-password.php">
                    <input type="hidden" name="csrf_token" value="<?= escape($_SESSION['csrf_token']) ?>">
                    <div class="form-grid">
                        <div class="form-group full-width">
                            <label for="current_password">Current Password *</label>
                            <input type="password" id="current_password" name="current_password" autocomplete="current-password" required maxlength="72">
                        </div>
                        <div class="form-group full-width">
                            <label for="new_password">New Password *</label>
                            <input type="password" id="new_password" name="new_password" autocomplete="new-password" minlength="8" maxlength="72" required>
                            <small>Use at least 8 characters, up to 72 UTF-8 bytes.</small>
                        </div>
                        <div class="form-group full-width">
                            <label for="confirm_password">Confirm New Password *</label>
                            <input type="password" id="confirm_password" name="confirm_password" autocomplete="new-password" minlength="8" maxlength="72" required>
                        </div>
                    </div>
                    <div class="form-actions">
                        <a href="profile.php" class="btn-secondary">Cancel</a>
                        <button type="submit" class="btn-primary">Change Password</button>
                    </div>
                </form>
            </section>
        </div>
    </main>
</body>
</html>
