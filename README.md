<div align="center">
  <img src="docs/assets/sprout-readme.png" alt="Lending System logo" width="104" />
  <h1>Lending System</h1>
  <p><strong>Staff lending operations, from application to repayment.</strong></p>
  <p>C# · Windows Forms · .NET Framework 4.8 · Microsoft SQL Server</p>
</div>

---

## About

Lending System is a desktop application for lending-office staff. It brings customer records, loan applications, approvals, disbursements, repayments, penalty assessment, cashier operations, and audit review into one workflow.

## Features

| Area | Capabilities |
| --- | --- |
| Customers and products | Maintain customer profiles, loan products, terms, and required documents. |
| Loan applications | Record applications, review documents, evaluate repayment capacity, and manage approval decisions and conditions. |
| Loan servicing | Release approved loans, generate repayment schedules, record payments, and allocate amounts to charges, interest, principal, and penalties. |
| Penalty assessment | Assess penalties for eligible overdue installments using each loan's grace period and penalty rate. |
| Cashier operations | Review cashier transactions, generate daily reports, and print receipts, disbursement vouchers, and reports. |
| Monitoring and audit | Review lending dashboards, portfolio attention items, and administrative audit records. |

## Lending workflow

```mermaid
flowchart LR
    A[Customer and product setup] --> B[Loan application]
    B --> C[Document review and evaluation]
    C --> D[Approval decision]
    D --> E[Loan release and schedule]
    E --> F[Payment and allocation]
    F --> G[Portfolio monitoring and penalties]
```

## User roles

- **Administrator:** user and product administration, audit review, and authorized lending workflows.
- **Loan Officer:** customer and application workflows, evaluations, and approval decisions within assigned authority.
- **Cashier/Teller:** cashier transactions, payment operations, and daily reports.

Access to application functions is controlled by role and, for approvals, the user's configured authority.

## Technology

- C# with Windows Forms
- .NET Framework 4.8
- Microsoft SQL Server through `Microsoft.Data.SqlClient`
- Krypton Toolkit controls

## Database structure and schema design

The ERD shows how the main database entities relate. The data dictionary lists the SQL Server columns, exact data types, nullability, primary and foreign keys, identity settings, defaults, and computed expressions from the local `LendingSystemDB` schema.

- [Entity relationship diagram](docs/entity-relationship-diagram.md)
- [SQL Server data dictionary](docs/data-dictionary.md)

## Getting started

1. Open `LendingSystem.slnx` in Visual Studio on Windows.
2. Configure the `LendingSystem` connection string in `LendingSystem/App.config` for a SQL Server database with the required schema.
3. Restore the NuGet packages and build the solution.
4. Run the application and sign in with an account configured in the database.

The penalty assessment job can be run manually by launching the application executable with `--run-penalty-job`.

## Database backup

The project includes a SQL Server backup of the demo database: [LendingSystemDB.bak](LendingSystem/Database/Backups/LendingSystemDB.bak). It contains fictional sample records for demonstrating the system and its required database structure.

To restore it in SQL Server Management Studio, right-click **Databases**, select **Restore Database**, choose **Device**, browse to the `.bak` file, and start the restore. If SQL Server reports that the database files cannot be created at their saved locations, choose **Files** in the restore window and set paths available to your SQL Server instance.

## Project documentation

| Document | Description |
| --- | --- |
| [Project documentation](docs/README.md) | Project overview and documentation guide. |
| [Project description](docs/project-description.md) | Objectives, users, scope, architecture, and technologies. |
| [Use case diagram](docs/use-case-diagram.md) | Staff roles and system functions. |
| [Entity relationship diagram](docs/entity-relationship-diagram.md) | Main data entities and relationships. |
| [SQL Server data dictionary](docs/data-dictionary.md) | Exact SQL column definitions, keys, defaults, and computed expressions. |
| [Class diagram](docs/class-diagram.md) | Representative implementation classes and dependencies. |

## Project scope

The desktop application supports staff-side borrower-account invitation, import, and linking. Borrower-facing portal screens are outside the desktop application's interface. Cash reconciliation is a temporary calculation and is not saved.
