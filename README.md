# 🚀 InstaPay Backend API

A secure digital wallet and money transfer backend inspired by **InstaPay**, built with **ASP.NET Core Web API** using **Layered Architecture** and modern backend development practices.

This project focuses on building a secure financial system with authentication, authorization, wallet management, money transfers, concurrency handling, and role-based administration.

---

## ✨ Features

### 🔐 Authentication

* User Registration
* Customer Login using Wallet Number
* Admin Login using Email
* JWT Authentication
* ASP.NET Identity
* Role-Based Authorization

### 💳 Wallet Management

* Automatic Wallet Creation
* Unique 16-Digit Wallet Number
* Deposit Money
* Balance Management
* Account Status Management

  * Active
  * Suspended
  * Closed

### 💸 Money Transfer

* Wallet-to-Wallet Transfers
* Atomic Database Transactions
* Concurrency Protection
* Deadlock Prevention
* Transaction History
* Automatic Transaction Reference Generation

### 👤 User Profile

* View Personal Information
* View Wallet Information
* Current Balance
* Last Transaction

### 🛠️ Admin Panel

* Search Users by Full Name
* Search Users by Email
* Search Users by Wallet Number
* View System Statistics
* Suspend Accounts
* Activate Accounts
* Deposit Balance
* Create New Admin

---

## 🔒 Security

* JWT Authentication
* ASP.NET Identity
* Strong Password Policy
* Account Lockout Protection
* Role-Based Authorization
* Wallet Number Extracted from JWT Token
* Database Transactions
* SQL Row Locking (`UPDLOCK`, `ROWLOCK`)
* Unique Database Constraints
* Restrict Delete Behavior
* Generic Login Error Messages
* Automatic Admin Seeding
* Secure Money Transfer Validation

---

## 🏛️ Architecture

```text
                ┌────────────────┐
                │  Controllers   │
                └───────┬────────┘
                        │
                        ▼
                ┌────────────────┐
                │    Services    │
                └───────┬────────┘
                        │
                        ▼
                ┌────────────────┐
                │ Repositories   │
                └───────┬────────┘
                        │
                        ▼
                ┌────────────────┐
                │ Entity Framework│
                │      Core       │
                └───────┬────────┘
                        │
                        ▼
                ┌────────────────┐
                │   SQL Server   │
                └────────────────┘
```

The project follows **Layered Architecture** with clear **Separation of Concerns**.

Every Service and Repository is implemented using Interfaces to support:

* Dependency Injection
* Loose Coupling
* Better Maintainability
* Easier Unit Testing

---

## 🧱 Technologies

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* ASP.NET Identity
* JWT Authentication
* LINQ
* Dependency Injection
* Repository Pattern
* Layered Architecture
* RESTful APIs
* Swagger / OpenAPI

---

## 🗄️ Database Design

### Entities

* AppUser
* Customer
* BankAccount
* Transaction

### Relationships

#### One-to-One

```text
AppUser ───────── Customer

AppUser ──────── BankAccount
```

#### One-to-Many

```text
BankAccount
      │
      ├──────── Sent Transactions
      │
      └──────── Received Transactions
```

---

## 💳 Money Transfer Flow

```text
User Login
     │
     ▼
Generate JWT Token
     │
     ▼
Transfer Request
     │
     ▼
Extract Wallet Number From JWT
     │
     ▼
Lock Sender & Receiver Accounts
     │
     ▼
Validate Accounts
     │
     ▼
Withdraw Balance
     │
     ▼
Deposit Balance
     │
     ▼
Save Transaction
     │
     ▼
Commit Database Transaction
```

---

## ⚡ Business Rules

* Customer must be at least **18 years old**
* National ID must be unique
* Wallet Number is generated automatically
* Wallet Number must be unique
* Only Active accounts can perform transfers
* Suspended or Closed accounts cannot transfer money
* Transactions cannot be modified after reaching a final state
* Users cannot transfer money from another user's wallet
* Every transfer is executed inside a Database Transaction

---

## 📌 Future Improvements

* Refresh Tokens
* OTP Verification
* Email Confirmation
* Redis Caching
* Notifications
* Background Jobs (Hangfire)
* Docker Support
* Unit Testing
* Integration Testing
* Clean Architecture
* CI/CD Pipeline

---

## 📷 API Preview

> Add Swagger screenshots here.

| Authentication | Transfer       |
| -------------- | -------------- |
| *(Screenshot)* | *(Screenshot)* |

| Profile        | Admin          |
| -------------- | -------------- |
| *(Screenshot)* | *(Screenshot)* |

---

## 👨‍💻 Author

**Youssef Ali**

Backend Developer (.NET)

* C#
* ASP.NET Core
* Entity Framework Core
* SQL Server
* REST APIs
* JWT Authentication

---

⭐ If you found this project useful, don't forget to **star** the repository.
