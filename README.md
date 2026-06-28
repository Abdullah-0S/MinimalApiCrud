# UserAuth

A minimal API project built with ASP.NET Core (.NET 10) to practice CRUD operations, OOP, and SOLID principles.

## What it does

- User CRUD via RESTful endpoints
- SQLite persistence using Entity Framework Core
- Password hashing with BCrypt
- AutoMapper for DTO mapping
- OpenAPI docs via Scalar

## Project structure

```
UserAuth/
├── models/         # Domain entities
├── DTOs/           # Request/response shapes
├── Data/           # IUserRepository + implementations (in-memory & SQLite)
├── Services/       # IUserService + UserService (business logic)
├── Routes/         # Minimal API route registration
└── Profile/        # AutoMapper profiles
```

## SOLID highlights

- **S** — Routes, services, and repositories each have one responsibility
- **O** — Swap storage backends without changing service logic
- **D** — `IUserRepository` and `IUserService` keep layers decoupled

## Running locally

```bash
dotnet run
```

API explorer available at `https://localhost:{port}/scalar/v1` in development.

## Stack

- .NET 10 Minimal API
- Entity Framework Core + SQLite
- AutoMapper
- BCrypt.Net
- Scalar (OpenAPI UI)
