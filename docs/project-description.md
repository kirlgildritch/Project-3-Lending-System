# Project Description: Lending System

## Overview

The Lending System is a Windows desktop application built with C# and Windows Forms on .NET Framework 4.8. It is intended to support a lending office's internal workflow: maintaining customer and loan-product records, accepting and evaluating applications, recording approval decisions and disbursements, and processing scheduled repayments.

The current implementation connects to Microsoft SQL Server using the `LendingSystemDB` database and Windows integrated security. Its code is organized into forms, managers, data repositories, domain models, calculators, security, and services.

## Purpose and users

The application supports staff who manage lending operations. User accounts have a role and an approval limit. The source includes user administration, authentication, an initial administrator setup, and a shared user session. The role labels in the system are data values; separate `Admin`, `LoanOfficer`, `Cashier`, and `Borrower` subclasses are not present in the current model.

## Main workflows

1. **Customer and product setup:** Staff maintain customer identity, contact, employment, income, classification, and credit-history information. Loan products define pricing, amount limits, terms, required documents, collateral settings, grace periods, and penalties.
2. **Application:** Staff create a loan application for a customer, choose a product term, record the requested amount and purpose, and may record a co-maker, collateral details, and supporting document review statuses.
3. **Evaluation and approval:** The system records credit and repayment-capacity assessments, existing-loan checks, approval decisions, conditions, and application status history. Approval decisions can record approval levels, approvers, overrides, and remarks.
4. **Disbursement and servicing:** Staff prepare and record loan disbursement. Loans retain product pricing terms and repayment totals. The application tracks due installments and outstanding amounts.
5. **Payment and penalties:** Staff record payments and their allocation to schedules and loan components. The system includes schedule and penalty calculation, overdue-loan handling, and transaction-based payment processing in the repository layer.
6. **Dashboard:** The desktop shell includes a dashboard for operational and portfolio summaries.

## Financial calculations

Money is represented as C# `decimal` in the domain models and calculators. Loan product configuration accepts diminishing-balance, flat-rate, add-on-rate, and compound-interest method labels. The project also contains calculators for amortization, repayment capacity, credit scoring, payment allocation, payment history, and penalties. Results used in production should be validated against independently calculated examples and the live database schema.

## Architecture

- **Forms and views:** WinForms screens for authentication, administration, customers, loan products, loan applications, approvals, disbursement, servicing, and dashboard use.
- **Managers:** Application-level operations and validation, such as customer, loan product, application, evaluation, approval, loan, payment, and penalty workflows.
- **Repositories:** SQL Server persistence through repository classes and `Microsoft.Data.SqlClient`.
- **Models:** Data structures for users, customers, products, applications, evaluations, loans, payment schedules, payments, allocations, penalties, and audit history.
- **Calculators:** Financial and credit calculations separated from the UI.
- **Services:** Background penalty job support and logging.

## Data and security

The application uses SQL Server and Windows integrated authentication as configured in `LendingSystem/Data/DatabaseConnection.cs`. Password hashes are handled by the security layer. Some critical repository workflows explicitly use SQL transactions. The included `LendingSystem/Database` scripts are incremental migrations; a full database creation script and backup are not included in the current repository snapshot.

## Scope and current limitations

This description reflects the source tree, not a runtime acceptance test. Reporting beyond dashboard and portfolio/overdue summaries, receipt printing, exports, borrower self-service, and messaging are not established by the current documentation files. Confirm available screens and workflows in the running application before presenting those as completed features. The schema diagram is an implementation-informed logical draft until checked against the actual SQL Server database.

## Technology

- C# / .NET Framework 4.8
- Windows Forms
- Microsoft SQL Server
- `Microsoft.Data.SqlClient`
- Git for version control
