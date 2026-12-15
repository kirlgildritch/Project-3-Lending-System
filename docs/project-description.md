# Project Description: Lending System

## Overview

Lending System is a Windows desktop application written in C# with Windows Forms and targeting .NET Framework 4.8. It supports staff operations for customer and product setup, loan origination and approval, loan release, collections, and operational monitoring. The UI uses Krypton Toolkit controls, while persistence is implemented with `Microsoft.Data.SqlClient` against SQL Server.

The configured connection string is named `LendingSystem` and points to `LendingSystemDB` on `localhost` with Windows integrated security (`LendingSystem/App.config`). Deployments can supply their own connection configuration.

## Purpose and users

The application is for lending-office staff. A `User` has a role value, active flag, and approval limit; there are no role-specific subclasses. The shell currently recognizes `Admin`, `Loan Officer`, and `Cashier/Teller` and uses role checks to show or block modules. On first run, it opens initial administrator setup when the user repository contains no users, then presents sign-in.

## Scope and implemented functionality

- **Identity and administration:** sign in/out, initial administrator setup, user account management, password change/reset workflows, approval limits, and administrator audit-log viewing/export.
- **Customers and borrower portal accounts:** create and maintain customer identity, contact, employment, income, and classification data. Staff can invite, import, and link borrower portal accounts and compare profile details. A `CustomerCreditHistory` model remains for credit-calculation inputs, but the current tree has no repository or manager for maintaining customer credit-history records.
- **Loan products:** configure product limits and pricing, interest type/method, service charges, terms, collateral requirements, grace periods, penalty rates, and required-document lists.
- **Loan applications:** create and edit applications, record purpose and requested amount, co-maker and collateral details, capture declared income/expenses, manage application document checklist/review status, and review status/approval history.
- **Evaluation and approval:** calculate credit score and repayment-capacity indicators, record evaluation outcomes, check existing/overdue loans, and record approval decisions, levels, approval amounts, overrides, remarks, and approval conditions.
- **Disbursement and servicing:** prepare and record loan releases, including release method/reference/remarks; retain loan term and product pricing details; view loan accounts and repayment schedules; record and allocate payments across service charge, interest, and principal; and assess and track penalties.
- **Cashier operations:** view a cashier dashboard and transaction history, generate date-based daily reports for collections and releases, calculate temporary (unsaved) cash reconciliation, inspect report transactions, and print the report. Payment receipts and loan disbursement vouchers have print-preview workflows.
- **Monitoring and scheduled work:** view lending dashboard/portfolio and overdue-loan attention data. The executable also accepts `--run-penalty-job` to run the penalty job and return a process exit code.

## Architecture

- **Forms and views:** WinForms screens grouped into authentication, administration, customers, products, applications/approvals, servicing, cashier operations, and dashboard modules.
- **Managers:** application operations and validation, including user, customer, borrower account, product, application, evaluation, approval, loan, payment, penalty, cashier report/dashboard, audit, and online-submission managers.
- **Repositories:** SQL-backed reads and writes organized by domain. Several multi-step financial or status operations use database transactions.
- **Models:** staff/customer/product, application/evaluation/approval, loan/schedule/payment/allocation/penalty, cashier report, borrower portal, and audit data.
- **Calculators:** credit scoring, income stability, repayment capacity, loan financial terms and schedules, payment allocation/history, and penalty calculations.
- **Services:** a penalty job runner and file logger, alongside security/session support for the desktop application.

## Borrower portal boundary

The current project includes borrower portal account management and online loan-submission model/manager/repository code. Staff-side account invite/import/link flows are present. However, borrower-facing portal forms and online-submission review screens are absent from the current project files, and the desktop shell does not navigate to submission review. This repository snapshot alone does not establish an end-to-end borrower self-service experience or a deployable portal application.

## Database and security

`DatabaseConnection` reads the named connection string from application configuration. User password handling is implemented by the security layer, and role checks are made in the shell and managers. Audit records are explicitly created by `CreateAuditLogs.sql`; that script adds an append-only trigger and JSON checks. The repository's SQL scripts are incremental migrations and demo data operations, not a complete initial schema. The ERD is therefore logical and must be checked against the deployed database for full table definitions, foreign keys, constraints, and nullability.

## Objectives

1. Keep customer, product, application, approval, loan, and collection records in a shared desktop workflow.
2. Support controlled lending decisions using credit and repayment-capacity calculations and recorded approval authority.
3. Track released-loan schedules, allocations, and overdue penalties.
4. Give cashiers transaction-level monitoring and printable daily summaries.
5. Provide role-gated access and an administrative audit trail for supported operations.

## Technologies

- C# / .NET Framework 4.8
- Windows Forms and Krypton Toolkit
- Microsoft SQL Server / `Microsoft.Data.SqlClient`
- Git

## Verification limits

This description reflects source and project configuration rather than a run-through of every workflow against a live database. The full initial schema is not in the repository, so exact database constraints and the deployed migration state cannot be verified here. The code shows a penalty-job command-line entry point, but does not establish how an operating-system scheduler is configured. No borrower-facing portal UI or online-submission review screen is present in this checkout.
