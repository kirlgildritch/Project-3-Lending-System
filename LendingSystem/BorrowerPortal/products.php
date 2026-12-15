
<?php

require_once __DIR__ . '/config/auth.php';

$borrower = requireBorrower();

try {

    $conn = getConnection();

    // Load active products
    $stmt = $conn->query("
        SELECT *
        FROM dbo.LoanProducts
        WHERE IsActive = 1
        ORDER BY ProductName
    ");

    $products = $stmt->fetchAll(PDO::FETCH_ASSOC);
    $stmt->closeCursor();

    // Load available terms
    $stmt = $conn->query("
        SELECT LoanProductId, TermMonths
        FROM dbo.LoanProductTerms
        ORDER BY TermMonths
    ");

    $terms = [];

    foreach ($stmt->fetchAll(PDO::FETCH_ASSOC) as $row) {
        $terms[$row['LoanProductId']][] = $row['TermMonths'];
    }

    $stmt->closeCursor();

    // Load document requirements
    $stmt = $conn->query("
        SELECT LoanProductId, DocumentName, IsRequired
        FROM dbo.LoanProductDocuments
        ORDER BY DocumentName
    ");

    $documents = [];

    foreach ($stmt->fetchAll(PDO::FETCH_ASSOC) as $row) {
        $documents[$row['LoanProductId']][] = $row;
    }

    $stmt->closeCursor();

} catch (PDOException $e) {

    error_log('Loan product loading failed.');

    http_response_code(503);

    exit('Unable to load loan products.');
}

function escape($value): string
{
    return htmlspecialchars(
        (string) ($value ?? ''),
        ENT_QUOTES,
        'UTF-8'
    );
}

function peso($amount): string
{
    return '₱' . number_format((float) $amount, 2);
}

?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">

    <meta name="viewport"
          content="width=device-width, initial-scale=1.0">

    <title>Loan Products | Borrower Portal</title>

   
    <link rel="stylesheet" href="css/products.css">
</head>
<body>

    <?php require __DIR__ . '/includes/sidebar.php'; ?>
    <main class="main-content">

        <header class="topbar">
            <h2>Loan Products</h2>

        </header>

        <div class="page-content">

            <section class="welcome-section">

                <h1>Explore Our Loan Products</h1>

                <p>Find a loan that suits your financial needs.</p>

            </section>

            <p class="product-count">
                <?= count($products) ?> available loan products
            </p>

            <section class="product-grid">

                <?php foreach ($products as $product): ?>

                    <?php

                    $id = $product['LoanProductId'];

                    $productTerms = $terms[$id] ?? [];

                    $productDocuments = $documents[$id] ?? [];

                    ?>

                    <article class="product-card">

                        <div class="product-header">

                            <span class="product-type">
                                <?= escape($product['InterestType']) ?>
                                Interest
                            </span>

                            <h2>
                                <?= escape($product['ProductName']) ?>
                            </h2>

                            <p>
                                <?= escape($product['InterestMethod']) ?>
                            </p>

                        </div>

                        <div class="product-amount">

                            <p>Loan Amount</p>

                            <h3>
                                <?= peso($product['MinimumAmount']) ?>
                                –
                                <?= peso($product['MaximumAmount']) ?>
                            </h3>

                        </div>

                        <div class="product-info">

                            <div>
                                <span>Service Charge</span>
                                <strong>
                                    <?= peso($product['ServiceCharge']) ?>
                                </strong>
                            </div>

                            <div>
                                <span>Grace Period</span>
                                <strong>
                                    <?= escape($product['GracePeriodDays']) ?>
                                    days
                                </strong>
                            </div>

                            <div>
                                <span>Collateral</span>
                                <strong>
                                    <?= $product['RequiresCollateral']
                                        ? 'Required'
                                        : 'Not Required' ?>
                                </strong>
                            </div>

                        </div>

                        <?php if ($product['RequiresCollateral']): ?>
                            <p>
                                <?= escape($product['CollateralDescription']) ?>
                            </p>
                        <?php endif; ?>

                        <div class="product-terms">

                            <h4>Available Terms</h4>

                            <?php if ($productTerms): ?>

                                <div class="term-list">

                                    <?php foreach ($productTerms as $term): ?>

                                        <span class="term-item">
                                            <?= escape($term) ?> months
                                        </span>

                                    <?php endforeach; ?>

                                </div>

                            <?php else: ?>

                                <p>No terms configured.</p>

                            <?php endif; ?>

                        </div>

                        <div class="product-requirements">

                            <h4>Document Requirements</h4>

                            <?php if ($productDocuments): ?>

                                <ul>

                                    <?php foreach ($productDocuments as $document): ?>

                                        <li>
                                            <?= escape($document['DocumentName']) ?>

                                            <?= $document['IsRequired']
                                                ? '(Required)'
                                                : '(Optional)' ?>
                                        </li>

                                    <?php endforeach; ?>

                                </ul>

                            <?php else: ?>

                                <p>No documents configured.</p>

                            <?php endif; ?>

                        </div>

                        <div class="product-actions">

                            <?php if (!empty($productTerms)): ?>

                        <a href="apply.php?product_id=<?= escape($id) ?>"
                        class="btn-primary">
                            Apply Now
                        </a>

                    <?php else: ?>

                        <button class="btn-primary" disabled>
                            Currently Unavailable
                        </button>

                    <?php endif; ?>

                        </div>

                    </article>

                <?php endforeach; ?>

            </section>

            <?php if (!$products): ?>

                <div class="empty-state">
                    <h3>No available loan products</h3>
                    <p>Please check again later.</p>
                </div>

            <?php endif; ?>

        </div>

    </main>

</body>
</html>
