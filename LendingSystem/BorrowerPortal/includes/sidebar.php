
<?php

$currentPage = basename($_SERVER['SCRIPT_NAME']);

$sidebarName = htmlspecialchars(
    $borrower['full_name'] ?? 'Borrower',
    ENT_QUOTES,
    'UTF-8'
);

$sidebarCsrf = htmlspecialchars(
    $_SESSION['csrf_token'],
    ENT_QUOTES,
    'UTF-8'
);

function borrowerPortalIcon(string $name): string
{
    static $icons = [
        'dashboard' => '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
        'products' => '<path d="m12 3 9 5-9 5-9-5 9-5Z"/><path d="m3 12 9 5 9-5"/><path d="m3 16 9 5 9-5"/>',
        'applications' => '<path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><path d="M14 2v6h6"/><path d="M8 13h8M8 17h8"/>',
        'loans' => '<rect x="3" y="5" width="18" height="14" rx="2"/><path d="M3 10h18"/><path d="M7 15h3"/>',
        'payments' => '<path d="M4 3h16v18l-2-1-2 1-2-1-2 1-2-1-2 1-2-1-2 1z"/><path d="M8 8h8M8 12h8M8 16h4"/>',
        'profile' => '<circle cx="12" cy="8" r="4"/><path d="M5 21a7 7 0 0 1 14 0"/>',
        'active-loans' => '<rect x="3" y="7" width="18" height="13" rx="2"/><path d="M8 7V5a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2M3 12h18M10 12v2h4v-2"/>',
        'pending' => '<path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><path d="M14 2v6h6"/><circle cx="12" cy="15" r="3"/><path d="M12 13.5v1.7l1 0.6"/>',
        'balance' => '<rect x="3" y="5" width="18" height="14" rx="2"/><path d="M3 10h18"/><path d="M16 15h2"/>',
        'next-payment' => '<rect x="3" y="4" width="18" height="17" rx="2"/><path d="M16 2v4M8 2v4M3 10h18"/><circle cx="12" cy="15" r="3"/><path d="M12 13.5v1.7l1 0.6"/>',
        'apply' => '<circle cx="12" cy="12" r="9"/><path d="M12 8v8M8 12h8"/>'
    ];

    if (!isset($icons[$name])) {
        return '';
    }

    return '<svg class="portal-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false">'
        . $icons[$name] . '</svg>';
}

$navigation = [
    'GENERAL' => [
        'dashboard.php' => ['label' => 'Dashboard', 'icon' => 'dashboard'],
        'products.php' => ['label' => 'Loan Products', 'icon' => 'products']
    ],
    'MY ACCOUNT' => [
        'applications.php' => ['label' => 'My Applications', 'icon' => 'applications'],
        'my-loans.php' => ['label' => 'My Loans', 'icon' => 'loans'],
        'payment-history.php' => ['label' => 'Payment History', 'icon' => 'payments'],
        'profile.php' => ['label' => 'My Profile', 'icon' => 'profile']
    ]
];

?>
<link rel="stylesheet" href="css/dashboard.css?v=5">

<aside class="sidebar">

    <div class="brand">
        <h2>Lending System</h2>
        <p>Borrower Portal</p>
    </div>

    <nav class="navigation">

        <?php foreach ($navigation as $group => $links): ?>

            <span class="nav-label">
                <?= $group ?>
            </span>

            <?php foreach ($links as $page => $item): ?>

                <a href="<?= $page ?>"
                   class="nav-link <?= $currentPage === $page ? 'active' : '' ?>">
                    <span class="nav-icon"><?= borrowerPortalIcon($item['icon']) ?></span>
                    <span><?= htmlspecialchars($item['label'], ENT_QUOTES, 'UTF-8') ?></span>
                </a>

            <?php endforeach; ?>

        <?php endforeach; ?>

    </nav>

    
<div class="sidebar-footer">

    <details class="account-dropdown">

        <summary class="account-trigger">

            <div class="account-avatar">
                <?= htmlspecialchars(
                    mb_strtoupper(mb_substr(
                        $borrower['full_name'] ?? 'B', 0, 1
                    )),
                    ENT_QUOTES,
                    'UTF-8'
                ) ?>
            </div>

            <div class="account-info">
                <div class="account-name">
                    <?= $sidebarName ?>
                </div>
                <p>Borrower</p>
            </div>

            <span class="account-chevron"></span>

        </summary>

        <div class="account-menu">

            <a href="change-password.php">
                Change Password
            </a>

            <form method="POST"
      action="/BorrowerPortal/api/logout.php"
      onsubmit="return confirm('Are you sure you want to sign out?');">

                <input type="hidden"
                    name="csrf_token"
                    value="<?= $sidebarCsrf ?>">

                <button type="submit" class="account-signout">
                    Sign Out
                </button>

            </form>

        </div>

    </details>

</div>


</aside>
