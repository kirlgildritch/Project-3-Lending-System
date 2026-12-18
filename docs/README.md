<div align="center">
  <img src="assets/sprout-readme.png" alt="Lending System logo" width="88" />
  <h1>Lending System</h1>
  <p><strong>Project Documentation</strong></p>
</div>

---

## Project overview

The Lending System is a Windows desktop application for managing lending-office operations. It organizes customer and loan-product records, loan applications and decisions, disbursements, repayments, penalties, cashier activity, and administrative monitoring in one staff workflow.

The system is intended for three staff roles: administrators, loan officers, and cashiers/tellers. Access to functions is controlled by role. The application is built with C# Windows Forms and stores operational records in Microsoft SQL Server.

## Main workflow

1. Staff maintain customer records and configure loan products, terms, and document requirements.
2. A loan officer records an application and supporting information.
3. Staff review documents, evaluate repayment capacity, and record approval decisions and conditions.
4. An approved loan is released and a repayment schedule is generated.
5. Cashiers record payments; the system allocates amounts to applicable charges, interest, and principal.
6. The system tracks overdue installments and assesses penalties. Staff can also review portfolio, cashier, and audit information.

## Documentation sections

- [Project description](project-description.md): purpose, objectives, scope, users, features, architecture, and technologies.
- [Use case diagram](use-case-diagram.md): functions associated with each staff role and the penalty-job operator.
- [Entity relationship diagram](entity-relationship-diagram.md): the main data entities and their relationships.
- [SQL Server data dictionary](data-dictionary.md): exact column types, nullability, keys, identities, defaults, and computed expressions.
- [Class diagram](class-diagram.md): representative application classes and their relationships.

## System scope

The desktop application supports staff workflows, including inviting, importing, and linking borrower portal accounts. Borrower-facing portal screens and online-submission review are outside the desktop application's user interface. Cash reconciliation is a temporary calculation and is not saved. Penalty assessment is available through a command-line job; automatic scheduling depends on the operating environment.
