# Library Management System API

A REST API for managing a library system: libraries, book catalog, physical book copies, members, and book loans (borrow/return).

## Project Overview

This API supports the core operations of a library management system:

- **Libraries** — branch/location information
- **Books** — catalog entries (title, author, ISBN)
- **Book Copies** — individual physical copies of a book held by a library (this is how "quantity" is modeled — a book with 3 copies at a branch has 3 `BookCopy` rows, each independently borrowable and status-tracked)
- **Members** — library patrons
- **Book Loans** — borrow/return transactions, with business rules enforced server-side (a copy can't be borrowed if it's not `Available`; returning flips it back)
- **Users** — internal system users (Admin/Librarian)

All records use soft delete (deleted rows are excluded from reads but not physically removed) and are stamped with audit fields (`CreatedBy`, `CreatedAtUtc`, `LastModifiedBy`, `LastModifiedAtUtc`).

## Prerequisites

Install the following before running the project:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (runs both the API and SQL Server 2022 containers)

Optional (only needed if you want to run/manage EF Core migrations manually instead of relying on the automatic startup migration):

- [`dotnet-ef`](https://learn.microsoft.com/ef/core/cli/dotnet) — `dotnet tool install --global dotnet-ef`

## How to Run

The project is fully containerized — one command starts both the API and its database.

1. Clone the repository.
2. From the solution root (where `docker-compose.yml` lives), run:
   ```bash
   docker compose up -d --build
   ```
3. Wait for both containers to become healthy, then the API is available at:
   - API base URL: `http://localhost:8080`
   - Swagger UI: `http://localhost:8080/swagger`
   - SQL Server (exposed for local tooling): `localhost,1433`

The database schema is created automatically on startup (EF Core migrations run at boot in the Development environment) — no manual setup required.

### Authenticating requests

Every endpoint requires an API key, sent via the `X-Api-Key` header:

```
X-Api-Key: <your-api-key>
```

**The API key value is in [`LibraryManagementSystemApi/appsettings.Development.json`](LibraryManagementSystemApi/appsettings.Development.json)**, under `Authentication:ApiKey`. You can also authorize directly in Swagger UI via the "Authorize" button.

### Running tests

```bash
dotnet test LibraryManagementSystemApi.sln
```

This runs both:
- **Unit tests** (`LibraryManagementSystemApi.UnitTests`) — service layer, mocked dependencies, no external requirements
- **Integration tests** (`LibraryManagementSystemApi.IntegrationTests`) — spins up a real, disposable SQL Server via Testcontainers, so **Docker must be running**

### Stopping the stack

```bash
docker compose down       # stops containers, keeps data (named volume persists)
docker compose down -v    # stops containers AND wipes the database volume
```

## Tech Stack

| Concern | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM / Database | Entity Framework Core 8 + SQL Server 2022 |
| API Versioning | Asp.Versioning (URL segment, e.g. `api/v1/books`) |
| Authentication | Custom API key scheme (`X-Api-Key` header) |
| API Documentation | Swashbuckle/Swagger, with XML-comment-driven descriptions |
| Logging | Serilog (structured request logging; console sink in dev) |
| Containerization | Docker + Docker Compose (separate `api` and `db` services) |
| Unit Testing | xUnit + Moq |
| Integration Testing | xUnit + `WebApplicationFactory` + Testcontainers (MsSql) |

## Architecture

The API follows **Clean Architecture** principles, organized as folders within a single project (`LibraryManagementSystemApi`):

```
LibraryManagementSystemApi/
├── Domain/              # Entities, enums, and BaseEntity (no dependencies on other layers)
│   ├── Entities/        # Book, Library, BookCopy, Member, BookLoan, User
│   ├── Enums/           # BookCopyStatus, UserRole
│   └── Common/          # BaseEntity (Id, audit columns, IsDeleted)
├── Application/         # Business logic — DTOs, service interfaces & implementations
│   ├── Books/, Libraries/, Members/, Users/, BookCopies/, BookLoans/
│   └── Common/          # PagedResult<T>, PagedQueryParameters
├── Infrastructure/      # EF Core DbContext, entity configurations, repositories
│   ├── Persistence/     # ApplicationDbContext, IEntityTypeConfiguration<T> per entity
│   ├── Repositories/    # Repository interfaces + implementations (data access)
│   └── Services/        # ICurrentUserService (resolves the calling identity for audit stamping)
├── Controllers/V1/      # API endpoints (thin — delegate to Application services)
├── Authentication/      # API key auth scheme
├── Middleware/          # Global exception handling
└── Logging/             # Serilog configuration
```

**Key relationships:**
- `Library` ↔ `Book` is many-to-many, resolved through `BookCopy` (each row = one physical copy at one library)
- `BookLoan` references a `Member` and a `BookCopy` — borrowing validates the copy is `Available` and flips it to `Borrowed`; returning reverses that
- `User` isn't linked via foreign keys — it's the identity behind every record's `CreatedBy`/`LastModifiedBy` audit columns

**Note on repository placement:** repository interfaces (e.g. `IBookRepository`) live in `Infrastructure/Repositories` alongside their implementations, rather than in `Application` — a deliberate deviation from the textbook Dependency Inversion layout, kept simple since everything is one project/assembly.
