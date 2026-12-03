# Architecture Guide — Smart University Management System

## Overview

The Smart University Management System is a **.NET 9.0** ASP.NET Core Web API backend built using **Clean Architecture** principles. It manages university academic operations — courses, students, professors, grades, enrollments, registrations, and more — with strict separation of concerns across four layers plus a test project.

This document explains the architecture, design patterns, security model, and technical decisions made during development.

---

## Solution Structure

```
smart-university-api/
├── Domain/                          # [Layer 1] Core Business Domain (no external deps)
│   ├── Entities/                    # Domain entities (Student, Course, Grade, Plaint, etc.)
│   ├── Enums/                       # Domain enumerations (DegreeType, PlaintStatus, etc.)
│   └── Interfaces/                  # Core domain interfaces (e.g., IEntity)
│   └── Domain.csproj
├── Applications/                    # [Layer 2] Business Logic / Use Cases
│   ├── Services/                    # Service implementations (PlaintService, etc.)
│   ├── Interfaces/                  # Service, repository, unit-of-work abstractions
│   ├── DTOs/                        # Request/Response DTOs per feature
│   ├── Mappers/                     # AutoMapper profiles (partial MappingProfile classes)
│   ├── Shared/                      # OperationResult / OperationResult<T> error handling
│   └── DependencyInjection.cs       # Application-layer DI registration
│   └── Applications.csproj
├── Infrastructure/                  # [Layer 3] Data Access & External Concerns
│   ├── Data/                        # EF Core DbContext, DbInitializer, Fluent configs
│   ├── Migrations/                  # SQL Server migration files
│   ├── Repositories/                # Repository implementations
│   ├── UnitOfWork/                  # Unit of Work (IUnitOfWork / UnitOfWork)
│   ├── Authentication/              # JWT generation & BCrypt password hashing
│   ├── Logger/                      # Application logging abstraction
│   ├── Settings/                    # Strongly-typed config models (JwtSettings, etc.)
│   └── DependencyInjection.cs       # Infrastructure-layer DI registration
│   └── Infrastructure.csproj
├── Presentation/                    # [Layer 4] Web API Host
│   ├── Controllers/                 # REST API endpoints (PlaintsController, etc.)
│   ├── Controllers/Common/          # ActionResultExtensions (Result → IActionResult)
│   ├── Program.cs                   # Entry point, middleware, JWT, Swagger/Scalar
│   ├── appsettings.json             # Connection strings & JWT configuration
│   ├── Presentation.http            # VS built-in HTTP client for endpoint testing
│   └── Presentation.csproj
└── UnitTests/                       # [Layer 5] Test Suite
    ├── Services/                    # xUnit + Moq service tests
    ├── Infrastructure.Tests/        # Repository / data access tests
    └── UnitTests.csproj
```

---

## Layer Responsibilities

### Domain
Contains pure business entities, enums, and core interfaces. Zero dependencies on external frameworks. Entities implement `IEntity` and encapsulate business state without knowing about persistence or presentation.

### Applications
Contains use-case orchestration: services, DTOs, validation, and AutoMapper mapping profiles. Depends only on `Domain`. Defines repository and service interfaces that `Infrastructure` implements. Uses `OperationResult<T>` for standardized success/failure handling.

### Infrastructure
Implements EF Core data access (`UniversityDbContext`), Fluent API configurations, concrete repositories, Unit of Work, JWT token generation, BCrypt password hashing, and idempotent database seeding (`DbInitializer`). Depends on `Domain` and `Applications`.

### Presentation
The ASP.NET Core host. Defines REST controllers, middleware pipeline (JWT auth, Swagger/Scalar, exception handling), and DI composition root. Depends on `Domain`, `Applications`, and `Infrastructure`.

### UnitTests
xUnit + Moq test suite covering services and infrastructure.

---

## Design Patterns

| Pattern | Location | Purpose |
|---------|----------|---------|
| **Repository** | `Infrastructure/Repositories`, `Applications/Interfaces/Repositories` | Abstract data access behind interfaces; entities are persisted without controllers knowing EF Core details. |
| **Unit of Work** | `Infrastructure/UnitOfWork/UnitOfWork.cs` | Coordinates multiple repositories within a single transaction via `CompleteAsync()`. |
| **OperationResult** | `Applications/Shared/OperationResult.cs` | Standardized success/failure pattern replacing exceptions for control flow; `Success(data)` / `Failure(error, ErrorType)`. |
| **AutoMapper** | `Applications/Mappers/*.cs` | Bidirectional entity ↔ DTO mapping via partial `MappingProfile` classes per feature. |
| **FluentValidation** | `Applications/Services/*.cs` | Request validation before business logic executes. |
| **CQRS-lite** | Controllers → Services → Repositories | Reads (queries) and writes (commands) are separated by method intent within services. |

---

## Domain Entities

### Core Entities
- **`Person`** — Base personal profile (first name, last name, DOB, address, phone, email, country).
- **`User`** — Login credentials linked 1-to-1 with `Person` (username, hashed password, active flag).
- **`Role`** — System roles (Admin, DepartmentHead, Faculty, Student, AdmissionsOfficer).
- **`UserRole`** — Many-to-many junction linking users to roles.

### Academic Entities
- **`Country`** — Country lookup (name, ISO code).
- **`Program`** — Academic program/department (code, name, duration, fees).
- **`Course`** — Course catalog (code, title, description, credit hours).
- **`Semester`** — Academic term (term code, term, year, start/end dates).
- **`Section`** — Scheduled course section linking course, semester, professor.
- **`Student`** — Student record linked to `Person`, with `CGPA`, `DegreeType`, `MilitaryStatus`.
- **`Professor`** — Faculty profile linked to `Person` (employee number, rank, specialization).
- **`Grade`** — Student course grade (score, date recorded, comments) linked to student/course/semester.
- **`Enrollment`** — Student enrollment into a program.
- **`Registration`** — Student registration into a section per semester.
- **`Prerequisite`** — Self-referencing course prerequisite relationships.

### New Features (Phase 2)
- **`Plaint`** — Grade appeal / complaint filed by a student against a grade. Fields: `StudentId`, `GradeId`, `Reason`, `Status` (Pending/Approved/Rejected), `AdminResponse`, `CreatedAt`.
- **`ExamSchedule`** — Exam timetable entry. Fields: `CourseId`, `SemesterId`, `ExamDate`, `StartTime`, `EndTime`, `CommitteePlace`, `SeatRange`.

---

## Error Handling: OperationResult

`OperationResult` (non-generic) and `OperationResult<T>` are C# 13 `record` types in `Applications/Shared/OperationResult.cs`.

- `OperationResult.Success()` / `OperationResult<T>.Success(data)` — success.
- `OperationResult.Failure(error, ErrorType)` / `OperationResult<T>.Failure(error, ErrorType)` — failure with typed error.
- `ErrorType` enum: `NotFound`, `BadRequest`, `Conflict`, `Unauthorized`, `InternalServerError`.

Presentation controllers convert results to HTTP via `ActionResultExtensions.ToActionResult()`:
- Success → `200 OK` / `201 Created` / `204 No Content`
- NotFound → `404`, BadRequest → `400`, Conflict → `409`, Unauthorized → `401`, default → `500`

---

## Security

### Authentication
- **JWT Bearer tokens** issued on successful login (`POST /api/auth/login`).
- Token settings live in `appsettings.json` under `JwtSettings` (secret, issuer, audience, expiry).
- Refresh token rotation via `RefreshToken` entity and `/api/auth/refresh`.

### Authorization
- **Role-Based Access Control (RBAC)** using `[Authorize(Roles = "...")]` on controllers/actions.
- Roles seeded idempotently by `DbInitializer`.

### Password Hashing
- **BCrypt.Net** (`BCrypt.Net.BCrypt.HashPassword` / `Verify`) for all stored passwords.

---

## Database & Migrations

- **Provider:** Microsoft SQL Server (EF Core 9.0).
- **DbContext:** `UniversityDbContext` (`Infrastructure/Data/UniversityDbContext.cs`).
- **Initial migration:** `InitialUniversitySchema` (single migration, `Migrations` folder regenerated).
- **Cascade behavior:** `DeleteBehavior.Restrict` used on all foreign keys to prevent cyclical cascade path conflicts on SQL Server.
- **Seeding:** `DbInitializer.SeedAsync(context)` runs idempotently on startup via `Program.cs` (`MigrateAsync` + `SeedAsync`). Creates roles, countries, admin/professor/student users, programs, courses, semesters, grades, plaints, and exam schedules.

---

## Plaint (Grade Appeal) Workflow

1. Student submits a `PlaintRequest` (student ID, grade ID, reason) → `POST /api/plaints`.
2. Service validates inputs, checks for duplicate plaints on the same grade, creates a `Plaint` with `Status = Pending`.
3. Admin/Faculty reviews via `PATCH /api/plaints/{id}/review` with `PlaintReviewRequest` (new status + optional admin response).
4. Student can list their plaints via `GET /api/plaints/student/{studentId}`.

---

## Exam Schedule (Timetable) Workflow

1. Authorized users create exam schedule entries → `POST /api/exam-schedules` (course, semester, date/time, room, seat range).
2. Query schedules by semester → `GET /api/exam-schedules/semester/{semesterId}`.
3. AutoMapper maps `Course.Title` → `CourseName` and `Semester.TermCode` → `SemesterTermCode` in responses.

---

## Dependency Injection

- `Applications/DependencyInjection.cs` registers services, validators, and AutoMapper.
- `Infrastructure/DependencyInjection.cs` registers `UniversityDbContext` (SQL Server), repositories, `IUnitOfWork`, auth services, logger, and settings.
- `Presentation/Program.cs` composes all layers, configures JWT authentication, Swagger/Scalar, and runs migration + seeding on startup.

---

## API Documentation

- **Swagger UI:** `/swagger` (Swashbuckle)
- **Scalar UI:** `/scalar/v1`
- Test credentials are auto-seeded: `admin` / `Admin123!`, `professor` / `Prof123!`, `student` / `Student123!`.

---

## Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET 9.0 / ASP.NET Core Web API |
| Language | C# 13 |
| ORM | Entity Framework Core 9.0 |
| Database | Microsoft SQL Server |
| Authentication | JWT Bearer + BCrypt.Net |
| Mapping | AutoMapper 14 |
| Validation | FluentValidation |
| API Docs | Swashbuckle (Swagger) + Scalar |
| Testing | xUnit, Moq, FluentAssertions |
