
<?php

function sendVerificationEmail(
    string $email,
    string $token
): bool {

    if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        return false;
    }

    $verificationLink =
        'http://localhost/BorrowerPortal/verify-email.php?token='
        . rawurlencode($token);

    $subject = 'Verify Your Borrower Account';

    $message = "Welcome to our Lending System!\r\n\r\n";

    $message .= "Thank you for creating a borrower account.\r\n\r\n";

    $message .= "Verify your email address using the link below:\r\n";

    $message .= $verificationLink . "\r\n\r\n";

    $message .= "This link will expire in 30 minutes.\r\n\r\n";

    $message .= "If you did not create this account, "
        . "please ignore this email.\r\n\r\n";

    $message .= "Lending System Team";

    $headers = [
        'From' => 'Lending System <noreply@lending.test>',
        'MIME-Version' => '1.0',
        'Content-Type' => 'text/plain; charset=UTF-8'
    ];

    return mail(
        $email,
        $subject,
        $message,
        $headers
    );
}
