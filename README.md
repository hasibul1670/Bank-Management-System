# Bank Management System - Console App System Design

## Project Goal

This project is a simple C# console-based Bank Management System.

The main purpose is to learn:

- Object-Oriented Programming
- Encapsulation
- Classes and Objects
- Constructor
- Properties
- List collection
- Service layer
- Basic banking operations

## Current Features

- Create customers
- Create bank accounts
- Deposit money
- Withdraw money
- Store transaction history
- Show account information
- Manage multiple bank accounts
- Search account by account number

## High-Level Architecture

```mermaid
flowchart TD
    Program["Program.cs<br/>Console App Entry Point"]
    BankService["BankService<br/>Manages Multiple Accounts"]
    BankAccount["BankAccount<br/>Single Account Business Logic"]
    Customer["Customer<br/>Account Owner Info"]
    Transaction["Transaction<br/>Deposit / Withdraw Record"]
    TransactionType["TransactionType enum<br/>Deposit, Withdraw, Transfer"]

    Program --> BankService
    BankService --> BankAccount
    BankAccount --> Customer
    BankAccount --> Transaction
    Transaction --> TransactionType
```

## Class Responsibility

| Class | Responsibility |
|---|---|
| `Program.cs` | Runs the application and calls other classes |
| `Customer` | Stores customer information |
| `BankAccount` | Handles deposit, withdraw, balance, and transactions |
| `Transaction` | Stores each money movement |
| `TransactionType` | Defines transaction types like Deposit and Withdraw |
| `BankService` | Manages multiple bank accounts |

## Object Relationship

```mermaid
classDiagram
    class Customer {
        +int Id
        +string Name
        +string PhoneNumber
    }

    class BankAccount {
        +string AccountNumber
        +Customer Owner
        +decimal Balance
        +IReadOnlyList~Transaction~ Transactions
        +Deposit(decimal amount)
        +Withdraw(decimal amount)
        +ShowAccountInfo()
    }

    class Transaction {
        +int Id
        +decimal Amount
        +DateTime CreatedAt
        +TransactionType Type
    }

    class TransactionType {
        <<enum>>
        Deposit
        Withdraw
        Transfer
    }

    class BankService {
        +IReadOnlyList~BankAccount~ Accounts
        +AddAccount(BankAccount account)
        +FindAccountByNumber(string accountNumber)
        +ShowAllAccounts()
    }

    BankService "1" --> "*" BankAccount
    BankAccount "1" --> "1" Customer
    BankAccount "1" --> "*" Transaction
    Transaction --> TransactionType
```

## Deposit Flow

```mermaid
sequenceDiagram
    participant User
    participant Program
    participant BankAccount
    participant TransactionList

    User->>Program: Enter deposit action
    Program->>BankAccount: Deposit(amount)
    BankAccount->>BankAccount: Validate amount
    BankAccount->>BankAccount: Increase Balance
    BankAccount->>TransactionList: Add Deposit Transaction
    BankAccount-->>Program: Deposit completed
    Program-->>User: Show updated account info
```

## Withdraw Flow

```mermaid
sequenceDiagram
    participant User
    participant Program
    participant BankAccount
    participant TransactionList

    User->>Program: Enter withdraw action
    Program->>BankAccount: Withdraw(amount)
    BankAccount->>BankAccount: Validate amount
    BankAccount->>BankAccount: Check balance

    alt Enough balance
        BankAccount->>BankAccount: Decrease Balance
        BankAccount->>TransactionList: Add Withdraw Transaction
        BankAccount-->>Program: Withdraw completed
    else Not enough balance
        BankAccount-->>Program: Show insufficient balance message
    end

    Program-->>User: Show result
```

## Data Flow

```mermaid
flowchart LR
    CustomerInput["Customer Data"]
    AccountInput["Account Data"]
    Operation["Deposit / Withdraw"]
    Account["BankAccount"]
    TransactionHistory["Transaction History"]
    Output["Console Output"]

    CustomerInput --> Account
    AccountInput --> Account
    Operation --> Account
    Account --> TransactionHistory
    Account --> Output
```

## Encapsulation Design

The transaction list is protected using a private list and public read-only access.

```csharp
private readonly List<Transaction> _transactions = new();

public IReadOnlyList<Transaction> Transactions => _transactions;
```

Meaning:

- `BankAccount` can add transactions internally.
- Outside code can only read transactions.
- Outside code cannot directly add, remove, or clear transactions.

This protects transaction history from accidental modification.

## Current Folder Structure

```text
Bank Management System
├── Program.cs
├── Classes
│   ├── Customer.cs
│   ├── BankAccount.cs
│   ├── Transaction.cs
│   └── BankService.cs
├── Types
│   └── TransactionType.cs
└── systemDesign.md
```

## Next Development Steps

1. Add stronger validation in `BankAccount`
2. Add transfer money feature
3. Add account type system
4. Learn inheritance with `SavingsAccount` and `CurrentAccount`
5. Learn interface using `IBankService`
6. Add unit testing
7. Add database with Entity Framework Core
8. Convert console app into ASP.NET Core Web API

## Future Web API Architecture

```mermaid
flowchart TD
    Client["Client<br/>React / Postman / Mobile"]
    API["ASP.NET Core Web API"]
    Service["Application Service Layer"]
    Domain["Domain Classes<br/>Customer, BankAccount, Transaction"]
    Database["Database<br/>SQL Server / PostgreSQL"]

    Client --> API
    API --> Service
    Service --> Domain
    Service --> Database
```

## Learning Concepts Covered

| Concept | Where Used |
|---|---|
| Class | `Customer`, `BankAccount`, `Transaction`, `BankService` |
| Object | `new Customer()`, `new BankAccount()` |
| Constructor | Creating `BankAccount` with required data |
| Encapsulation | `private readonly List` and `IReadOnlyList` |
| Method | `Deposit`, `Withdraw`, `ShowAccountInfo` |
| Enum | `TransactionType` |
| Collection | `List<BankAccount>`, `List<Transaction>` |
| Service Layer | `BankService` |

