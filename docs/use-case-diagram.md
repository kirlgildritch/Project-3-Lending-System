# Use Case Diagram

The diagram shows the staff-facing workflows visible in the current implementation. Optional borrower self-service and external SMS/email services are not represented as implemented actors.

```mermaid
flowchart LR
  Admin[Administrator]
  Officer[Loan Officer]
  Teller[Cashier / Teller]
  Staff[Authorized Staff]

  subgraph System[Lending System]
    UC1((Sign in / sign out))
    UC2((Manage users and approval limits))
    UC3((Manage customer profiles))
    UC4((Manage loan products, terms, and documents))
    UC5((Create and update loan applications))
    UC6((Review application documents))
    UC7((Assess credit and repayment capacity))
    UC8((Approve, condition, or reject application))
    UC9((Review application and approval history))
    UC10((Prepare and record loan disbursement))
    UC11((View amortization and payment schedule))
    UC12((Record payment and allocation))
    UC13((Assess and track penalties))
    UC14((Review dashboard and portfolio status))
  end

  Admin --> UC1
  Admin --> UC2
  Admin --> UC3
  Admin --> UC4
  Admin --> UC9
  Admin --> UC14
  Admin --> UC8

  Officer --> UC1
  Officer --> UC3
  Officer --> UC5
  Officer --> UC6
  Officer --> UC7
  Officer --> UC8
  Officer --> UC9
  Officer --> UC11
  Officer --> UC14

  Teller --> UC1
  Teller --> UC10
  Teller --> UC11
  Teller --> UC12
  Teller --> UC13
  Teller --> UC14

  Staff --> UC3
  Staff --> UC5
  Staff --> UC6
  Staff --> UC11
```

## Actor notes

- **Administrator:** manages user accounts and can use the override-capable approval workflow subject to application rules.
- **Loan Officer:** handles customer and application workflows, evaluation, approval decisions within assigned authority, and portfolio review.
- **Cashier / Teller:** represents the operational role for disbursement and collections workflows. Confirm the exact role permissions in the running application; role names are stored as values on `User`.
- **Authorized Staff:** included for shared customer, application, document, and schedule actions where the source does not clearly constrain a single role.
