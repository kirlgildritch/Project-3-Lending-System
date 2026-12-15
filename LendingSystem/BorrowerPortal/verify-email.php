
<?php

require_once __DIR__ . '/config/database.php';

ini_set('display_errors', '0');

header('Cache-Control: no-store');
header('Referrer-Policy: no-referrer');

$isPost = $_SERVER['REQUEST_METHOD'] === 'POST';

$token = $isPost
    ? ($_POST['token'] ?? '')
    : ($_GET['token'] ?? '');

$success = false;
$showConfirm = false;
$isInvitation = false;
$message = '';
// Must match the desktop invitation marker; activation replaces it with the borrower's chosen password hash.
$invitationPasswordHash = '$2y$12$jOAQVHeUiZM//XRKooJluOlAw.OhducEs5K8yfr/bWmN.UV3T0S5e';

if (!is_string($token) ||
    !preg_match('/^[a-f0-9]{64}$/D', $token)) {

    $message = 'Invalid verification link.';

} elseif (!$isPost) {

    try {
        $conn = getConnection();
        $stmt = $conn->prepare("SELECT ba.CustomerId, ba.PasswordHash
            FROM dbo.BorrowerEmailVerificationTokens t
            INNER JOIN dbo.BorrowerAccounts ba ON ba.BorrowerAccountId = t.BorrowerAccountId
            WHERE t.TokenHash = ? AND t.UsedAt IS NULL
                AND t.ExpiresAt > SYSUTCDATETIME() AND ba.IsActive = 1
                AND ba.EmailVerifiedAt IS NULL");
        $stmt->execute([hash('sha256', $token)]);
        $account = $stmt->fetch(PDO::FETCH_ASSOC);
        $stmt->closeCursor();

        if (!$account) {
            $message = 'This verification link is invalid, expired or already used.';
        } else {
            $isInvitation = $account['CustomerId'] !== null &&
                hash_equals($invitationPasswordHash, $account['PasswordHash']);
            $showConfirm = true;
            $message = $isInvitation
                ? 'Set a password and verify your email to activate your borrower account.'
                : 'Confirm your email address to activate email verification.';
        }
    } catch (Throwable $e) {
        error_log('Email verification link lookup failed.');
        $message = 'Unable to validate this link. Please try again.';
    }

} else {

    $conn = null;

    try {

        $conn = getConnection();
        $tokenHash = hash('sha256', $token);

        $conn->beginTransaction();

        // Lock the token and account so activation can only complete once.
        $stmt = $conn->prepare("
            SELECT t.TokenId, t.BorrowerAccountId, ba.CustomerId, ba.PasswordHash
            FROM dbo.BorrowerEmailVerificationTokens t WITH (UPDLOCK, HOLDLOCK)
            INNER JOIN dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
                ON ba.BorrowerAccountId = t.BorrowerAccountId
            WHERE t.TokenHash = ? AND t.UsedAt IS NULL
                AND t.ExpiresAt > SYSUTCDATETIME()
                AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NULL
        ");

        $stmt->execute([$tokenHash]);

        $record = $stmt->fetch(PDO::FETCH_ASSOC);
        $stmt->closeCursor();

        if (!$record) {

            throw new InvalidArgumentException(
                'This verification link is invalid, expired or already used.'
            );
        }

        $isInvitation = $record['CustomerId'] !== null &&
            hash_equals($invitationPasswordHash, $record['PasswordHash']);

        if ($isInvitation) {
            $password = $_POST['password'] ?? null;
            $confirmPassword = $_POST['confirm_password'] ?? null;
            if (!is_string($password) || !is_string($confirmPassword) ||
                mb_strlen($password, 'UTF-8') < 8 || strlen($password) > 72 ||
                strpos($password, "\0") !== false || $password !== $confirmPassword) {
                throw new InvalidArgumentException(
                    'Passwords must match and contain between 8 and 72 bytes.'
                );
            }

            $passwordHash = password_hash($password, PASSWORD_DEFAULT);
        }

        // Set the borrower password for invitations and verify the account.
        $sql = $isInvitation
            ? "UPDATE dbo.BorrowerAccounts SET PasswordHash = ?, EmailVerifiedAt = SYSUTCDATETIME() WHERE BorrowerAccountId = ? AND IsActive = 1 AND EmailVerifiedAt IS NULL"
            : "UPDATE dbo.BorrowerAccounts SET EmailVerifiedAt = SYSUTCDATETIME() WHERE BorrowerAccountId = ? AND IsActive = 1 AND EmailVerifiedAt IS NULL";
        $stmt = $conn->prepare($sql);

        $isInvitation
            ? $stmt->execute([$passwordHash, $record['BorrowerAccountId']])
            : $stmt->execute([$record['BorrowerAccountId']]);

        if ($stmt->rowCount() !== 1) {

            throw new InvalidArgumentException(
                'This account is inactive or already verified.'
            );
        }

        $stmt->closeCursor();

        // Mark the token as used
        $stmt = $conn->prepare("
            UPDATE dbo.BorrowerEmailVerificationTokens
            SET UsedAt = SYSUTCDATETIME()
            WHERE TokenId = ?
        ");

        $stmt->execute([$record['TokenId']]);
        $stmt->closeCursor();

        $conn->commit();

        $success = true;
        $message = $isInvitation
            ? 'Your account is activated. You can now sign in with your new password.'
            : 'Your email has been successfully verified!';

    } catch (Throwable $e) {

        if ($conn && $conn->inTransaction()) {
            $conn->rollBack();
        }

        if ($e instanceof InvalidArgumentException) {
            $message = $e->getMessage();
            $showConfirm = $isInvitation;
        } else {
            error_log('Email verification failed.');
            $message = 'Verification failed. Please try again.';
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

    <title>Email Verification | Borrower Portal</title>

    <link rel="stylesheet" href="css/auth.css">
</head>
<body>

    <main class="auth-container">

        <div class="auth-card">

            <header class="auth-header">

                <div class="brand">Lending System</div>

                <h1><?= $success ? 'Account Activated' : ($isInvitation ? 'Set Up Your Account' : 'Email Verification') ?></h1>

            </header>

            <div id="formMessage"
                 class="<?= $success
                     ? 'success'
                     : (($showConfirm && !$isPost)
                         ? 'verification-notice'
                         : 'error') ?>">

                <?= htmlspecialchars(
                    $message,
                    ENT_QUOTES,
                    'UTF-8'
                ) ?>

            </div>

            <?php if ($showConfirm): ?>

                <form method="post" action="verify-email.php">

                    <input type="hidden"
                           name="token"
                           value="<?= htmlspecialchars(
                               $token,
                               ENT_QUOTES,
                               'UTF-8'
                           ) ?>">

                    <?php if ($isInvitation): ?>
                        <div class="form-group">
                            <label for="password">Create password</label>
                            <input id="password" type="password" name="password"
                                   minlength="8" maxlength="72" autocomplete="new-password" required>
                        </div>

                        <div class="form-group">
                            <label for="confirm_password">Confirm password</label>
                            <input id="confirm_password" type="password" name="confirm_password"
                                   minlength="8" maxlength="72" autocomplete="new-password" required>
                        </div>
                    <?php endif; ?>

                    <button type="submit" class="btn-primary">
                        <?= $isInvitation ? 'Activate Account' : 'Verify Email' ?>
                    </button>

                </form>

            <?php endif; ?>

            <footer class="auth-footer">
                <a href="login.html">Continue to Sign In</a>
            </footer>

        </div>

    </main>

</body>
</html>
