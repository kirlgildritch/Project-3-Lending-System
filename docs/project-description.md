# Project Description: Lending System

## 1. Introduction

The Lending System is a desktop application that supports the daily work of a lending office. It provides staff with a shared workflow for maintaining customers and loan products, processing loan applications, recording decisions and releases, tracking repayments, and monitoring cashier and portfolio activity.

The application is developed in C# using Windows Forms and targets .NET Framework 4.8. Microsoft SQL Server stores the lending and operational records.

## 2. Project purpose

The purpose of the system is to organize lending operations in a single application and maintain the information needed throughout the loan lifecycle. It supports controlled loan decisions, consistent repayment schedules, payment allocation, overdue monitoring, and cashier reporting.

## 3. Objectives

### General objective

To provide lending-office staff with an integrated desktop system for managing customer, loan, repayment, and operational records.

### Specific objectives

1. Maintain customer information, loan products, terms, and document requirements.
2. Record loan applications, supporting documents, evaluations, approval decisions, and approval conditions.
3. Calculate loan terms and repayment schedules when a loan is released.
4. Record payments and allocate them to service charges, interest, principal, and applicable penalties.
5. Identify overdue loans and assess penalties according to the loan's configured grace period and penalty rate.
6. Provide portfolio and cashier transaction summaries, printable reports, and an administrative audit trail.
7. Restrict application functions according to staff roles and approval authority.

## 4. Users and responsibilities

| User role | Main responsibilities |
| --- | --- |
| Administrator | Manage users and loan products, access audit information, and use authorized lending workflows. |
| Loan Officer | Maintain customer records, prepare loan applications, review information, evaluate applications, and record approval decisions within assigned authority. |
| Cashier/Teller | Record payments, view cashier transactions and daily reports, and perform cashier operations allowed by the application. |
| Penalty-job operator | Run the command-line penalty assessment job as a scheduled or manual operational task. |

Application role checks determine which modules a staff member can access. Approval limits are stored with user accounts and used in approval workflows.

## 5. System scope and features

### Customer and account management

Staff can create and maintain customer identity, contact, employment, income, and classification information. Customer workflows also support inviting, importing, and linking borrower portal accounts.

### Loan product setup

Administrators configure product limits, interest rules, service charges, repayment terms, collateral requirements, grace periods, penalty rates, and required documents.

### Loan origination and approval

Staff create and update applications, record the loan purpose and requested amount, provide declared income and expenses, manage document checklists, and review application history. Evaluation calculates credit and repayment-capacity information. Approval workflows record decisions, approval levels, amounts, overrides, remarks, and conditions.

### Loan release and repayment

Authorized staff prepare and record loan releases, including the release method and reference details. The system stores the loan's financial terms and repayment schedule. Cashiers and other authorized staff record payments and allocate them across applicable charges, interest, principal, and penalties.

### Penalty assessment

The system assesses penalties for eligible unpaid installments after the configured grace period. The assessment job can be started with the `--run-penalty-job` command-line argument. The application prevents duplicate assessments for the same schedule and assessment date. Automatic execution requires an operating-system scheduler or another external process.

### Monitoring and cashier reporting

Staff can view lending dashboard and portfolio attention information. Cashiers can review transaction history and generate date-based reports for collections and loan releases. The daily report can be printed and includes a cash reconciliation calculation. Reconciliation inputs and results are temporary and are not saved.

### Audit and security

The system uses sign-in, password handling, role checks, and approval limits to control access. Audit records capture supported operational changes and can be reviewed by authorized administrators.

## 6. Loan processing workflow

1. A staff member creates or selects a customer record.
2. A loan officer prepares an application using an available loan product and term.
3. Required documents are recorded and reviewed.
4. The application is evaluated using available credit, income, expenses, and repayment-capacity information.
5. Authorized approvers record an approval, conditional approval, or rejection.
6. Once approved, staff record the release and the system creates the loan account and repayment schedule.
7. Cashiers record repayments. The system allocates each payment and updates the corresponding schedule and loan balances.
8. The penalty job assesses eligible overdue installments. Staff can review outstanding balances and operational reports.

## 7. System architecture

The application uses a layered design:

- **User interface:** Windows Forms screens and reusable views provide the desktop workflow.
- **Managers:** coordinate operations, enforce validation and business rules, and connect user interface actions to data operations.
- **Repositories:** execute SQL Server queries and persistence operations for each domain.
- **Models:** represent users, customers, products, applications, loans, schedules, payments, penalties, reports, and audit information.
- **Calculators:** calculate loan terms, repayment schedules, credit and repayment indicators, payment allocations, and penalties.
- **Services:** run scheduled operational work such as penalty assessment and write job logs.

## 8. Data storage

The application obtains its SQL Server connection from the `LendingSystem` connection string in `LendingSystem/App.config`. The configured development connection uses Windows integrated security and targets `LendingSystemDB` on the local machine. Deployment environments can provide their own connection configuration.

Core data entities include users, customers, loan products and terms, loan applications, evaluations, approval decisions, loans, repayment schedules, payments, payment allocations, penalties, cashier report data, and audit logs. Borrower portal accounts and online-submission data are also represented in the project.

The diagrams in this documentation summarize the application's main logical entities and classes. Database scripts in the project provide incremental schema changes and demo data operations; database deployment should use the complete schema and migration set maintained for the target environment.

## 9. Technologies

- C# and .NET Framework 4.8
- Windows Forms and Krypton Toolkit
- Microsoft SQL Server
- Microsoft.Data.SqlClient
- Git for source control

## 10. Scope and limitations

- The desktop application supports staff-side borrower-account invitation, import, and linking. Borrower-facing portal screens are not part of this desktop application.
- Online-submission models and data operations are present, while submission-review screens are not exposed through the desktop navigation.
- Cash reconciliation is a temporary calculation; it is not persisted as a financial record.
- Penalty assessment is implemented as a command-line job. Automatic execution must be configured separately in the operating environment.
- Exact database deployment requirements, including the complete initial schema, must be maintained with the database release materials.
