# Lending System documentation

This documentation describes the current checked-out C# Windows desktop application and its SQL Server access. It is based on the source, project file, configuration, and SQL scripts in this repository; it is not a runtime verification of a deployed database.

- [Project description](project-description.md): purpose, scope, architecture, and current workflows.
- [Class diagram](class-diagram.md): principal implementation classes and their relationships.
- [Use case diagram](use-case-diagram.md): actions available to the desktop application's roles.
- [Entity relationship diagram](entity-relationship-diagram.md): database entities referenced by the application and scripts.

## Current implementation at a glance

The application is a C# WinForms desktop client targeting .NET Framework 4.8. It connects to SQL Server database `LendingSystemDB` using the `LendingSystem` connection string in `LendingSystem/App.config` and Windows integrated security.

Current staff workflows cover authentication and user administration; customer and loan-product maintenance; loan application entry, document review, evaluation, and approval; loan release; payment recording and allocation; penalty assessment; portfolio and cashier dashboards; cashier daily reports; and administrative audit-log review. Cashiers can print payment receipts, disbursement vouchers, and daily reports. Staff can invite, import, and link borrower portal accounts from customer workflows.

The repository also contains borrower portal account and online-submission models, managers, repositories, and SQL usage. Borrower-facing portal screens are absent from the current project files, and the desktop navigation does not expose online-submission review; this documentation therefore does not describe borrower self-service as a currently accessible desktop use case.

## Database documentation limits

The database folder contains incremental migration scripts and a demo reset/seed script, but no complete initial schema or database backup. The ERD combines explicit DDL in the migrations with table and column usage in current repository queries. Verify the complete schema, constraints, data types, and cardinalities against the deployed SQL Server database before using the diagram as a deployment specification.
