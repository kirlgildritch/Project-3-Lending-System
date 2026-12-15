<?php
require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

function dashboardEscape($value): string
{
    return htmlspecialchars((string) ($value ?? ''), ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

function dashboardPeso($value): string
{
    return '₱' . number_format((float) $value, 2);
}

$fullName = dashboardEscape($borrower['full_name'] ?? 'Borrower');
$accountId = $borrower['borrower_account_id'];

try {
    $conn = getConnection();

    $stmt = $conn->prepare("
        SELECT 1 FROM dbo.BorrowerProfiles
        WHERE BorrowerAccountId = ?
    ");
    $stmt->execute([$accountId]);
    $isProfileComplete = (bool) $stmt->fetchColumn();
    $stmt->closeCursor();

    // Keep the existing online application tracking behavior.
    $stmt = $conn->prepare("
        SELECT s.SubmissionId, p.ProductName, s.RequestedAmount,
               s.SubmittedAt,
               CASE WHEN s.SubmissionStatus = 'Converted'
                    THEN COALESCE(a.ApplicationStatus, 'Forwarded for Evaluation')
                    ELSE s.SubmissionStatus END AS CurrentStatus
        FROM dbo.OnlineLoanSubmissions s
        INNER JOIN dbo.LoanProductTerms t
            ON s.LoanProductTermId = t.LoanProductTermId
        INNER JOIN dbo.LoanProducts p ON t.LoanProductId = p.LoanProductId
        LEFT JOIN dbo.LoanApplications a
            ON s.ApplicationId = a.ApplicationId AND a.CustomerId = ?
        WHERE s.BorrowerAccountId = ?
        ORDER BY s.SubmittedAt DESC, s.SubmissionId DESC
    ");
    $stmt->execute([$borrower['customer_id'], $accountId]);
    $applications = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    $pendingApplications = 0;
    foreach ($applications as $application) {
        if (in_array($application['CurrentStatus'], [
            'Submitted', 'Pending', 'Under Review', 'Needs Revision',
            'Forwarded for Evaluation'
        ], true)) {
            $pendingApplications++;
        }
    }
    $recentApplications = array_slice($applications, 0, 5);

    // Resolve loan ownership using the current verified account link.
    // Do not count approved but unreleased loans.
    $stmt = $conn->prepare("
        SELECT COUNT(CASE WHEN l.LoanStatus = 'Active' THEN 1 END) AS ActiveLoans,
               COALESCE(SUM(CASE WHEN l.OutstandingBalance > 0
                                 THEN l.OutstandingBalance ELSE 0 END), 0) AS OutstandingBalance
        FROM dbo.Loans l
        INNER JOIN dbo.BorrowerAccounts ba ON ba.CustomerId = l.CustomerId
        INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
        WHERE ba.BorrowerAccountId = ?
          AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
          AND c.IsActive = 1 AND l.DisbursementDate IS NOT NULL
    ");
    $stmt->execute([$accountId]);
    $summary = $stmt->fetch(PDO::FETCH_ASSOC);
    $stmt->closeCursor();
    $activeLoans = (int) ($summary['ActiveLoans'] ?? 0);
    $outstandingBalance = $summary['OutstandingBalance'] ?? 0;

    // Read stored schedules, including overdue and partly paid installments.
    // The remaining scheduled amount excludes separately assessed penalties.
    $stmt = $conn->prepare("
        SELECT TOP (5) ps.LoanId, ps.InstallmentNumber, ps.DueDate,
               ps.TotalDue, ps.AmountPaid, ps.PaymentStatus,
               ps.TotalDue - ps.AmountPaid AS RemainingDue,
               CASE WHEN ps.DueDate < CAST(SYSDATETIME() AS date)
                    THEN 1 ELSE 0 END AS PastDueDate
        FROM dbo.PaymentSchedules ps
        INNER JOIN dbo.Loans l ON l.LoanId = ps.LoanId
        INNER JOIN dbo.BorrowerAccounts ba ON ba.CustomerId = l.CustomerId
        INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
        WHERE ba.BorrowerAccountId = ?
          AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
          AND c.IsActive = 1 AND l.DisbursementDate IS NOT NULL
          AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted')
          AND ps.TotalDue > ps.AmountPaid
        ORDER BY ps.DueDate ASC, ps.LoanId ASC, ps.InstallmentNumber ASC, ps.ScheduleId ASC
    ");
    $stmt->execute([$accountId]);
    $upcomingPayments = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();
    $nextPayment = $upcomingPayments[0] ?? null;

    $stmt = $conn->prepare("
        SELECT TOP (5) p.PaymentId, p.LoanId, p.PaymentDate,
               p.PaymentAmount, p.PaymentMethod
        FROM dbo.Payments p
        INNER JOIN dbo.Loans l ON l.LoanId = p.LoanId
        INNER JOIN dbo.BorrowerAccounts ba ON ba.CustomerId = l.CustomerId
        INNER JOIN dbo.Customers c ON c.CustomerId = l.CustomerId
        WHERE ba.BorrowerAccountId = ?
          AND ba.IsActive = 1 AND ba.EmailVerifiedAt IS NOT NULL
          AND c.IsActive = 1 AND l.DisbursementDate IS NOT NULL
        ORDER BY p.PaymentDate DESC, p.PaymentId DESC
    ");
    $stmt->execute([$accountId]);
    $recentPayments = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();
} catch (PDOException $e) {
    error_log('Borrower dashboard loading failed.');
    http_response_code(503);
    exit('Unable to load dashboard. Please try again later.');
}

$csrfToken = dashboardEscape($_SESSION['csrf_token']);
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Dashboard | Borrower Portal</title>
    <link rel="stylesheet" href="css/applications.css">
</head>
<body>
    <?php require __DIR__ . '/includes/sidebar.php'; ?>
    <main class="main-content">
        <header class="topbar">
            <h2>Dashboard</h2>
            <p class="topbar-context">Manage your loans and applications.</p>
        </header>
        <div class="page-content">
            <section class="welcome-section">
                <h1>Welcome, <?= $fullName ?>!</h1>
            </section>
            <?php if (!$isProfileComplete): ?>
                <section class="profile-notice">
                    <div>
                        <h3>Complete your borrower profile</h3>
                        <p>Provide your personal information before applying for a loan.</p>
                    </div>
                    <a href="profile.php" class="btn-primary">Complete Profile</a>
                </section>
            <?php endif; ?>
            <section class="summary-grid">
                <div class="summary-card">
                    <span class="summary-card-icon"><?= borrowerPortalIcon('active-loans') ?></span>
                    <p>Active Loans</p>
                    <h2><?= $activeLoans ?></h2>
                </div>
                <div class="summary-card">
                    <span class="summary-card-icon"><?= borrowerPortalIcon('pending') ?></span>
                    <p>Pending Applications</p>
                    <h2><?= $pendingApplications ?></h2>
                </div>
                <div class="summary-card summary-card-balance">
                    <span class="summary-card-icon"><?= borrowerPortalIcon('balance') ?></span>
                    <p>Outstanding Balance</p>
                    <h2><?= dashboardPeso($outstandingBalance) ?></h2>
                </div>
                <div class="summary-card summary-card-next-payment">
                    <span class="summary-card-icon"><?= borrowerPortalIcon('next-payment') ?></span>
                    <p>Next Payment</p>
                    <h2><?= $nextPayment ? dashboardPeso($nextPayment['RemainingDue']) : '—' ?></h2>
                    <?php if ($nextPayment): ?>
                        <p class="due-note <?= (int) $nextPayment['PastDueDate'] ? 'past-due' : '' ?>">
                            <?= (int) $nextPayment['PastDueDate'] ? 'Past due: ' : 'Due: ' ?>
                            <?= dashboardEscape(date('M d, Y', strtotime($nextPayment['DueDate']))) ?>
                        </p>
                    <?php else: ?>
                        <p class="due-note">No unpaid installments</p>
                    <?php endif; ?>
                </div>
            </section>
            <section class="quick-actions">
                <h2>Quick Actions</h2>
                <div class="action-grid">
                    <a href="products.php" class="action-card">
                        <span class="action-card-icon"><?= borrowerPortalIcon('products') ?></span>
                        <span class="action-card-content"><h3>Loan Products</h3><p>Explore available loan offers.</p></span>
                    </a>
                    <a href="products.php" class="action-card action-card-primary">
                        <span class="action-card-icon"><?= borrowerPortalIcon('apply') ?></span>
                        <span class="action-card-content"><h3>Apply for a Loan</h3><p>Submit a new loan application.</p></span>
                    </a>
                    <a href="applications.php" class="action-card">
                        <span class="action-card-icon"><?= borrowerPortalIcon('applications') ?></span>
                        <span class="action-card-content"><h3>My Applications</h3><p>Track your application status.</p></span>
                    </a>
                    <a href="my-loans.php" class="action-card">
                        <span class="action-card-icon"><?= borrowerPortalIcon('loans') ?></span>
                        <span class="action-card-content"><h3>My Loans</h3><p>View balances and repayments.</p></span>
                    </a>
                </div>
            </section>
            <section class="recent-section">
                <div class="section-header">
                    <h2>Upcoming and Unpaid Payments</h2>
                    <a href="my-loans.php" class="btn-view">View Loans</a>
                </div>
                <p class="dashboard-note">Earliest unpaid installments first, including past due dates. Amounts exclude separate penalties.</p>
                <?php if ($upcomingPayments): ?>
                    <div class="table-container">
                        <table class="applications-table">
                            <thead><tr><th>Loan</th><th>Installment</th><th>Due Date</th><th>Remaining Due</th><th>Status</th><th>Action</th></tr></thead>
                            <tbody>
                            <?php foreach ($upcomingPayments as $payment): ?>
                                <tr>
                                    <td>#<?= (int) $payment['LoanId'] ?></td>
                                    <td><?= (int) $payment['InstallmentNumber'] ?></td>
                                    <td><?= dashboardEscape(date('M d, Y', strtotime($payment['DueDate']))) ?></td>
                                    <td class="dashboard-money"><?= dashboardPeso($payment['RemainingDue']) ?></td>
                                    <td>
                                        <span class="schedule-status"><?= dashboardEscape($payment['PaymentStatus']) ?></span>
                                        <?php if ((int) $payment['PastDueDate']): ?>
                                            <span class="payment-past-due">Past due</span>
                                        <?php endif; ?>
                                    </td>
                                    <td><a class="btn-view" href="loan-details.php?id=<?= (int) $payment['LoanId'] ?>">View Details</a></td>
                                </tr>
                            <?php endforeach; ?>
                            </tbody>
                        </table>
                    </div>
                <?php else: ?>
                    <div class="empty-state"><h3>No unpaid installments</h3><p>Payment schedules will appear when you have a released loan with unpaid installments.</p></div>
                <?php endif; ?>
            </section>
            <section class="recent-section">
                <div class="section-header">
                    <h2>Recent Applications</h2>
                    <a href="applications.php" class="btn-view">View All</a>
                </div>
                <?php if ($recentApplications): ?>
                    <div class="table-container">
                        <table class="applications-table">
                            <thead><tr><th>Reference No.</th><th>Loan Product</th><th>Amount</th><th>Status</th><th>Action</th></tr></thead>
                            <tbody>
                            <?php foreach ($recentApplications as $app): ?>
                                <?php $status = $app['CurrentStatus']; $statusClass = strtolower(str_replace(' ', '-', $status)); ?>
                                <tr>
                                    <td>APP-<?= dashboardEscape(str_pad((string) $app['SubmissionId'], 5, '0', STR_PAD_LEFT)) ?></td>
                                    <td><?= dashboardEscape($app['ProductName']) ?></td>
                                    <td class="dashboard-money"><?= dashboardPeso($app['RequestedAmount']) ?></td>
                                    <td><span class="status-badge <?= dashboardEscape($statusClass) ?>"><?= dashboardEscape($status) ?></span></td>
                                    <td><a class="btn-view" href="application-details.php?id=<?= (int) $app['SubmissionId'] ?>">View Details</a></td>
                                </tr>
                            <?php endforeach; ?>
                            </tbody>
                        </table>
                    </div>
                <?php else: ?>
                    <div class="empty-state"><h3>No recent applications</h3><p>Your applications will appear here.</p></div>
                <?php endif; ?>
            </section>
            <section class="recent-section">
                <div class="section-header">
                    <h2>Recent Payments</h2>
                    <a href="payment-history.php" class="btn-view">View All</a>
                </div>
                <?php if ($recentPayments): ?>
                    <div class="table-container">
                        <table class="applications-table">
                            <thead><tr><th>Payment Date</th><th>Loan</th><th>Method</th><th>Amount Paid</th></tr></thead>
                            <tbody>
                            <?php foreach ($recentPayments as $payment): ?>
                                <tr>
                                    <td><?= dashboardEscape(date('M d, Y', strtotime($payment['PaymentDate']))) ?></td>
                                    <td><a class="btn-view" href="loan-details.php?id=<?= (int) $payment['LoanId'] ?>">#<?= (int) $payment['LoanId'] ?></a></td>
                                    <td><?= dashboardEscape($payment['PaymentMethod']) ?></td>
                                    <td class="dashboard-money"><?= dashboardPeso($payment['PaymentAmount']) ?></td>
                                </tr>
                            <?php endforeach; ?>
                            </tbody>
                        </table>
                    </div>
                <?php else: ?>
                    <div class="empty-state"><h3>No recent payments</h3><p>Your recorded payments will appear here.</p></div>
                <?php endif; ?>
            </section>
        </div>
    </main>
</body>
</html>
