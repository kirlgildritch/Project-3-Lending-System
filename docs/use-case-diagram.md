# Use Case Diagram

The use case diagram summarizes how lending-office staff interact with the Lending System. It shows the principal functions assigned to administrators, loan officers, cashiers/tellers, and the operator who runs the penalty assessment job. The roles correspond to account role values enforced by the application.

```mermaid
flowchart LR
  Admin[Administrator]
  Officer[Loan Officer]
  Cashier[Cashier / Teller]
  Operator[Job operator]

  subgraph System[Lending System desktop application]
    UC1((Sign in and sign out))
    UC2((Change own password))
    UC3((Manage users, roles, and approval limits))
    UC4((Review audit log and export results))
    UC5((Manage customer records))
    UC6((Invite, import, and link borrower portal accounts))
    UC7((Manage loan products, terms, and document requirements))
    UC8((Create and update loan applications))
    UC9((Review application documents))
    UC10((Evaluate credit and repayment capacity))
    UC11((Approve, condition, or reject applications))
    UC12((Review application and approval history))
    UC13((Prepare, record, and print loan release))
    UC14((View loan accounts and repayment schedules))
    UC15((Record payments and allocate to installments))
    UC16((Run overdue penalty assessment job))
    UC17((View lending dashboard and portfolio attention items))
    UC18((View cashier dashboard and transaction history))
    UC19((Generate and print cashier daily report))
    UC20((Print payment receipts))
    UC21((Calculate daily cash reconciliation))
  end

  Admin --> UC1
  Officer --> UC1
  Cashier --> UC1
  Admin --> UC2
  Officer --> UC2
  Cashier --> UC2
  Admin --> UC3
  Admin --> UC4
  Admin --> UC5
  Officer --> UC5
  Admin --> UC6
  Officer --> UC6
  Admin --> UC7
  Admin --> UC8
  Officer --> UC8
  Admin --> UC9
  Officer --> UC9
  Admin --> UC10
  Officer --> UC10
  Admin --> UC11
  Officer --> UC11
  Admin --> UC12
  Officer --> UC12
  Admin --> UC13
  Officer --> UC13
  Cashier --> UC13
  Admin --> UC14
  Officer --> UC14
  Cashier --> UC14
  Admin --> UC15
  Officer --> UC15
  Cashier --> UC15
  Operator --> UC16
  Admin --> UC17
  Officer --> UC17
  Cashier --> UC18
  Cashier --> UC19
  Cashier --> UC21
  Admin --> UC20
  Officer --> UC20
  Cashier --> UC20
```

## Actor and system boundary

- Administrators and loan officers perform the origination and approval activities allowed by their roles and approval authority.
- Cashiers/tellers perform the cashier, payment, and reporting activities allowed by their role.
- Staff can invite, import, or link borrower portal accounts. Borrower-facing portal activities are outside this desktop application's use case boundary.
- The penalty-job operator starts overdue penalty assessment with the `--run-penalty-job` command-line option. Automatic scheduling is configured separately from the desktop application.
- Cash reconciliation is calculated for review and is not stored as a saved report value.
