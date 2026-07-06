<div align="center">

# ⚽ League Manager System

### A Modern Football League Management RESTful API built with ASP.NET Core using Clean Architecture, CQRS, Domain-Driven Design, and Enterprise Design Patterns.

[![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-5C2D91?style=for-the-badge&logo=dotnet)](https://learn.microsoft.com/aspnet/core)
[![C#](https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=c-sharp)](https://learn.microsoft.com/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![Entity Framework Core](https://img.shields.io/badge/EF_Core-ORM-68217A?style=for-the-badge)](https://learn.microsoft.com/ef/)
[![JWT](https://img.shields.io/badge/JWT-Authentication-black?style=for-the-badge&logo=jsonwebtokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger)](https://swagger.io/)
[![MediatR](https://img.shields.io/badge/MediatR-CQRS-blue?style=for-the-badge)](https://github.com/jbogard/MediatR)
[![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)](#license)

</div>

---

# 📖 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Technologies Used](#-technologies-used)
- [Architecture & Design](#️-architecture--design)
- [Application Flow](#-application-flow)
- [Project Structure](#-project-structure)
- [Database Design](#-database-design)
- [Swagger Documentation](#-swagger-documentation)
- [API Modules](#-api-modules)
- [Example Endpoints](#-example-endpoints)
- [How to Run Locally](#️-how-to-run-locally)
- [Configuration](#️-configuration)
- [Authentication & Authorization](#-authentication--authorization)
- [Validation](#-validation)
- [Exception Handling](#-exception-handling)
- [Future Improvements](#-future-improvements)
- [Author](#-author)

---

# 📚 Overview

League Manager System is a modern RESTful Web API designed to manage football leagues and their core operations.

The project follows **Clean Architecture** and **CQRS (Command Query Responsibility Segregation)** to keep business logic independent from infrastructure while ensuring maintainability, scalability, and testability.

It provides secure authentication using **ASP.NET Core Identity**, **JWT Access Tokens**, **Refresh Tokens**, and **Role-Based Authorization**, alongside a rich football management domain including clubs, leagues, players, stadiums, matches, and transfers.

This project was built as a portfolio-grade backend application following enterprise development practices.

---

# ✨ Features

## ⚽ Football Management

- Club Management
- League Management
- Player Management
- Stadium Management
- Match Scheduling
- Match Completion
- Match Cancellation
- Transfer Management
- Transfer Approval & Rejection

---

## 🔐 Authentication

- ASP.NET Core Identity
- JWT Authentication
- Refresh Tokens
- Role-Based Authorization
- Secure Password Hashing

---

## 🏛️ Architecture

- Clean Architecture
- CQRS
- Domain-Driven Design (DDD)
- Repository Pattern
- Unit of Work
- Specification Pattern
- Dependency Injection
- Manual Mapping

---

## 🛡️ API Features

- FluentValidation
- Global Exception Handling
- API Versioning
- Swagger / OpenAPI
- Pagination Support
- Auditable Entities
- Soft Delete
- Value Objects

---

# 🧰 Technologies Used

| Category | Technology |
|----------|------------|
| Language | C# |
| Framework | ASP.NET Core Web API (.NET 10) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity + JWT Bearer |
| Authorization | Role-Based Authorization |
| Validation | FluentValidation |
| Documentation | Swagger (OpenAPI) |
| API Versioning | Asp.Versioning |
| Mediator | MediatR |
| Object Mapping | Manual Mapping |
| Architecture | Clean Architecture |
| Design Patterns | CQRS, Repository, Unit of Work, Specification |

---

# 🏗️ Architecture & Design

The project follows **Clean Architecture** combined with the **CQRS** pattern to achieve a clear separation of concerns, maintainability, scalability, and testability.

## 📦 Project Layers

```text
┌─────────────────────────────┐
│           API               │
│ Controllers • Middleware    │
└──────────────┬──────────────┘
               │
               ▼
┌─────────────────────────────┐
│        Application          │
│ CQRS • MediatR • DTOs       │
│ Validators • Interfaces     │
└──────────────┬──────────────┘
               │
               ▼
┌─────────────────────────────┐
│          Domain             │
│ Entities • Value Objects    │
│ Enums • Business Rules      │
└──────────────▲──────────────┘
               │
               ▼
┌─────────────────────────────┐
│       Infrastructure        │
│ EF Core • Identity          │
│ Repositories • SQL Server   │
└─────────────────────────────┘
```

---

## 🎯 Key Design Patterns

- ✅ Clean Architecture
- ✅ CQRS
- ✅ Repository Pattern
- ✅ Unit of Work
- ✅ Specification Pattern
- ✅ Dependency Injection
- ✅ MediatR
- ✅ DTO Pattern
- ✅ Value Objects
- ✅ Manual Mapping

---

# 🔄 Application Flow

```text
                    Client
                       │
                       ▼
              ASP.NET Core API
      (Controllers & Middleware)
                       │
                       ▼
                MediatR (CQRS)
             ┌─────────┴─────────┐
             ▼                   ▼
         Commands             Queries
             │                   │
             └─────────┬─────────┘
                       ▼
                    Handlers
                       │
                       ▼
         Repository + Unit of Work
                       │
                       ▼
            Specification Pattern
                       │
                       ▼
              Entity Framework Core
                       │
                       ▼
                  SQL Server
```

---

# 📂 Project Structure

The solution is organized following **Clean Architecture** principles, where each project has a single responsibility.

```text
LeagueManagerSystem
│
├── assets
│   ├── auth-database.png
│   ├── league-database.png
│   ├── swagger-1.png
│   └── swagger-2.png
│
├── LeagueManager.API
│
├── LeagueManager.Application
│
├── LeagueManager.Domain
│
└── LeagueManager.Infrastructure
```

---

## 📁 Project Responsibilities

| Project | Responsibility |
|----------|----------------|
| **LeagueManager.API** | API Endpoints, Controllers, Middleware, Dependency Injection |
| **LeagueManager.Application** | Business Logic, CQRS, DTOs, Validators, Interfaces |
| **LeagueManager.Domain** | Entities, Value Objects, Business Rules |
| **LeagueManager.Infrastructure** | EF Core, Identity, Authentication, Repositories, SQL Server |

---

# 🗄️ Database Design

The project uses **SQL Server** with Entity Framework Core.

The domain model has been designed following Domain-Driven Design principles and includes support for Value Objects, Identity, Auditing, and Soft Delete.

## ⚽ League Management Database

![League Database](assets/images/league-database.PNG)

---

## 🔐 Authentication & Identity

![Authentication Database](assets/images/auth-database.PNG)

---

# 📸 Swagger Documentation

Interactive API documentation is available through Swagger.

It allows developers to explore, test, and understand every endpoint directly from the browser.

## Swagger Overview

![Swagger](assets/images/swagger-1.PNG)

---

![Swagger](assets/images/swagger-2.PNG)

---

# ⚽ API Modules

The API currently provides endpoints for the following modules:

| Module | Description |
|----------|-------------|
| 🔐 Authentication | User registration, login, JWT, refresh tokens, role management |
| ⚽ Clubs | Manage football clubs |
| 🏆 Leagues | League management |
| 👤 Players | Player management |
| 🏟 Stadiums | Stadium management |
| 🥅 Matches | Schedule, complete and cancel matches |
| 🔄 Transfers | Player transfer management |

---

# 📦 Example Endpoints

## 🔐 Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/auth/register` | Register a new user |
| POST | `/api/v1/auth/login` | Authenticate user |
| POST | `/api/v1/auth/refresh-token` | Refresh access token |
| POST | `/api/v1/auth/revoke-token` | Revoke refresh token |
| POST | `/api/v1/auth/add-role` | Assign role to a user |

---

## ⚽ Clubs

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/clubs` | Retrieve all clubs |
| GET | `/api/v1/clubs/{id}` | Retrieve club details |
| POST | `/api/v1/clubs` | Create a new club |
| PUT | `/api/v1/clubs/{id}` | Update club information |
| DELETE | `/api/v1/clubs/{id}` | Delete a club |

---

## 🏆 Leagues

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/leagues` | Retrieve all leagues |
| GET | `/api/v1/leagues/{id}` | Retrieve league details |
| POST | `/api/v1/leagues` | Create a league |
| PUT | `/api/v1/leagues/{id}` | Update league |
| DELETE | `/api/v1/leagues/{id}` | Delete a league |

---

## 👤 Players

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/players` | Retrieve all players |
| GET | `/api/v1/players/{id}` | Retrieve player details |
| POST | `/api/v1/players` | Register a player |
| PUT | `/api/v1/players/{id}` | Update player |
| DELETE | `/api/v1/players/{id}` | Delete player |

---

## 🏟 Stadiums

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/stadiums` | Retrieve all stadiums |
| GET | `/api/v1/stadiums/{id}` | Retrieve stadium details |
| POST | `/api/v1/stadiums` | Create stadium |
| PUT | `/api/v1/stadiums/{id}` | Update stadium |
| DELETE | `/api/v1/stadiums/{id}` | Delete stadium |

---

## 🥅 Matches

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/matches` | Retrieve all matches |
| GET | `/api/v1/matches/{id}` | Retrieve match details |
| POST | `/api/v1/matches` | Schedule a match |
| PUT | `/api/v1/matches/{id}/complete` | Complete a match |
| PUT | `/api/v1/matches/{id}/reschedule` | Reschedule a match |
| PUT | `/api/v1/matches/{id}/cancel` | Cancel a match |

---

## 🔄 Transfers

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/transfers` | Retrieve all transfers |
| GET | `/api/v1/transfers/{id}` | Retrieve transfer details |
| POST | `/api/v1/transfers` | Create transfer request |
| PUT | `/api/v1/transfers/{id}/approve` | Approve transfer |
| PUT | `/api/v1/transfers/{id}/reject` | Reject transfer |
| PUT | `/api/v1/transfers/{id}/cancel` | Cancel transfer request |

---
🎯Players Workflow

Player
   │
Transfer Request
   │
Pending
   │
───────────────
│             │
Approve     Reject
│             │
▼             ▼
Transfer   Closed
Completed

🎯Match Lifecycle

Scheduled
    │
    ▼
In Progress
    │
    ▼
Completed

or

Cancelled

# ⚙️ How to Run Locally

## 📋 Prerequisites

Before running the project, make sure you have the following installed:

- .NET 10 SDK
- SQL Server
- Entity Framework Core CLI Tools
- Visual Studio 2022 / Visual Studio Code
- Git

---

## 📥 Clone the Repository

```bash
git clone https://github.com/MahmoudRagab22/LeagueManagerSystem.git

cd LeagueManagerSystem
```

---

## 📦 Restore Dependencies

```bash
dotnet restore
```

---

## ⚙️ Configure the Application

Open:

```text
LeagueManager.API/appsettings.json
```

Update the following settings:

```json
{
  "ConnectionStrings": {
    "Default": "YOUR_SQL_SERVER_CONNECTION"
  },

  "JWT": {
    "Key": "YOUR_SECRET_KEY",
    "Issuer": "LeagueManager",
    "Audience": "LeagueManagerUsers",
    "DurationInMinutes": 60
  }
}
```

---

## 🗄️ Apply Database Migrations

```bash
dotnet ef database update --project LeagueManager.Infrastructure --startup-project LeagueManager.API
```

---

## ▶️ Run the API

```bash
dotnet run --project LeagueManager.API
```

---

## 🌐 Open Swagger

Navigate to:

```text
https://localhost:xxxx/swagger
```

---

# 🔐 Authentication & Authorization

The API secures endpoints using **ASP.NET Core Identity** and **JWT Bearer Authentication**.

### Authentication Features

- User Registration
- User Login
- JWT Access Token
- Refresh Token
- Token Revocation
- Role Assignment
- Secure Password Hashing

---

### Authorization

Role-based authorization is used to protect sensitive endpoints.

Example:

- **Admin**
  - Create Clubs
  - Update Clubs
  - Delete Clubs
  - Manage Transfers
  - Manage Leagues

- **User**
  - Access authorized endpoints
  - View league information

---

### Authentication Flow

```text
Client
   │
POST Login
   │
   ▼
AuthController
   │
   ▼
Validate Credentials
   │
   ▼
Generate JWT
Generate Refresh Token
   │
   ▼
Return Access Token
```

---

# ✅ Validation

The project uses **FluentValidation** to validate incoming requests before reaching the business logic.

Validation includes:

- Required fields
- String length validation
- Email validation
- URL validation
- Business rule validation
- Custom validation rules

This helps keep controllers clean while centralizing validation logic.

---

# ❗ Exception Handling

A centralized exception handling middleware is used to provide consistent error responses.

Handled exceptions include:

- Bad Request (400)
- Unauthorized (401)
- Forbidden (403)
- Not Found (404)
- Conflict (409)
- Internal Server Error (500)

Example response:

```json
{
  "status": 404,
  "title": "Not Found",
  "detail": "The requested resource could not be found."
}
```

---

# 📄 API Response

The API returns appropriate HTTP status codes following RESTful principles.

| Status Code | Description |
|-------------|-------------|
| 200 | Success |
| 201 | Resource Created |
| 204 | No Content |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Resource Not Found |
| 409 | Conflict |
| 500 | Internal Server Error |

---

# 📈 Scalability

The project has been designed with scalability in mind by leveraging:

- Clean Architecture
- CQRS
- Dependency Injection
- Repository Pattern
- Unit of Work
- Specification Pattern
- MediatR
- Separation of Concerns

This architecture allows new modules and business features to be added with minimal impact on the existing codebase.

---
# 🚀 Future Improvements

The project is continuously evolving. Planned enhancements include:

- ✅ Unit Testing & Integration Testing
- ✅ Docker Support
- ✅ CI/CD Pipeline

---

# 🤝 Contributing

Contributions are welcome!

If you'd like to improve this project:

1. Fork the repository.
2. Create a new feature branch.

```bash
git checkout -b feature/your-feature
```

3. Commit your changes.

```bash
git commit -m "Add your feature"
```

4. Push your branch.

```bash
git push origin feature/your-feature
```

5. Open a Pull Request.

---

# 📊 Project Highlights

✔ Clean Architecture

✔ CQRS + MediatR

✔ Repository Pattern

✔ Unit of Work

✔ Specification Pattern

✔ Domain-Driven Design

✔ ASP.NET Core Identity

✔ JWT Authentication

✔ Refresh Tokens

✔ Role-Based Authorization

✔ FluentValidation

✔ Global Exception Handling

✔ Entity Framework Core

✔ SQL Server

✔ Swagger Documentation

✔ API Versioning

✔ Manual Mapping

✔ Value Objects

✔ Auditable Entities

✔ Soft Delete

---

# 📬 Contact

If you have any questions or suggestions, feel free to reach out.

- GitHub: https://github.com/MahmoudRagab22
- LinkedIn: *https://www.linkedin.com/in/mahmoud-ragab-7bba4a199/*

---

# 👨‍💻 Author

**Mahmoud Ragab Bakry Ali**

Backend Developer specializing in **ASP.NET Core**, **Entity Framework Core**, and **RESTful API Development**.

Passionate about building scalable backend systems following modern software architecture and engineering best practices.

---

# ⭐ Support

If you found this project useful, consider giving it a ⭐ on GitHub.

It helps support the project and motivates future improvements.

---

# 📄 License

This project is licensed under the **MIT License**.

Feel free to use, modify, and distribute it for educational and personal purposes.

---

<div align="center">

### ⭐ Thanks for visiting this repository!

**Happy Coding 🚀**

</div>