# Smart University Management System

A comprehensive, robust University Management System designed to digitize and streamline academic operations. Built with a modern **Clean Architecture** approach using **.NET 9.0** and **Microsoft SQL Server**.

---

## 👨‍💻 Backend Ownership & Status
- **Alaa (علاء)** 
- **Amr (عمرو)**  
### Current Progress
- Updating the solution from **.NET 9** to **.NET 10** and upgrading the database environment from **SQL Server 21** to **SQL Server 22** under `backend/smart-university-api`.
- Database schema and initial migrations are configured for **SQL Server 22**, along with core modules (`Auth`, `Students`, `Courses`, `Grades`, `Enrollments`, `Plaints`, `ExamSchedules`, etc.) and documentation (`ARCHITECTURE_GUIDE.md`, `floorplan.html`).

### In Progress / Next Steps
- Implementing **Smart Attendance** (`QR` / `PIN` + location verification) with real-time updates via **SignalR** and **Redis**.
- Refining endpoints, DTOs, and integration contracts with the rest of the team.
---

## 🚀 Features

- **Academic Operations**: Full course catalog, section scheduling, prerequisites management, and student registration.
- **Student Lifecycle**: Comprehensive workflow from admission to graduation, including document verification, entrance exams, and interviews.
- **Student Profile Extensions**: CGPA, Degree Type, and Military Status tracking on student records.
- **Grade Appeals (Plaints)**: Students can file grade appeals; admins can review and approve/reject with responses.
- **Exam Timetable**: Exam schedule management with course, semester, date/time, room, and seat range.
- **Faculty Management**: Professor profiles, academic ranks, and department assignments.
- **Authentication & Security**: JWT-based authentication with Role-Based Access Control (RBAC) and BCrypt password hashing.
- **Financial Tracking**: Financial holds and student service fee management.
- **Modern API & Auto-Seeding**: Documented with Swagger and Scalar, featuring automatic database migrations and idempotent sample data seeding on startup.

---

## 🏗️ Architecture

The system strictly adheres to **Clean Architecture** principles with clear separation of concerns:

- **Domain**: Pure business entities, enums, and core domain rules (zero external dependencies).
- **Applications**: Business use cases, service implementations, DTOs, AutoMapper profiles, and repository/service interfaces.
- **Infrastructure**: Entity Framework Core implementation with Microsoft SQL Server, Fluent API configurations, repositories, Unit of Work, JWT/BCrypt services, and database seeding.
- **Presentation**: RESTful API controllers, middleware pipeline, Swagger/Scalar setup, and dependency injection host.

See [`ARCHITECTURE_GUIDE.md`](ARCHITECTURE_GUIDE.md) for a detailed architectural deep-dive.

---

## 📁 Project Structure & File Responsibilities

```text
university-management-system/
├── README.md                                   # Project documentation, setup guide, schema, and test credentials
├── ARCHITECTURE_GUIDE.md                       # Detailed architecture, patterns, security, and DB decisions
├── LICENSE.txt                                 # MIT License file
├── .gitignore                                  # Specifies files/folders ignored by Git (bin, obj, .vs, etc.)
├── .gitattributes                              # Git line-ending and file-handling configurations
└── smart-university-api/                             # Main .NET 9.0 Backend Solution
    │
    ├── Domain/                                 # [Layer 1] Core Business Domain
    │   ├── Entities/                           # Database entity classes (User, Person, Student, Professor, Course, Plaint, ExamSchedule, etc.)
    │   ├── Enums/                              # System enumerations (SystemRole, StudentStatus, AcademicRank, DegreeType, PlaintStatus, etc.)
    │   └── Domain.csproj                       # Domain project configuration file
    │
    ├── Applications/                           # [Layer 2] Application Business Logic
    │   ├── Services/                           # Core business logic implementations (Auth, Student, Course, Grade, Plaint, ExamSchedule, etc.)
    │   ├── Interfaces/                         # Abstractions for repositories, services, UnitOfWork, and logging
    │   ├── DTOs/                               # Data Transfer Objects for API requests and responses
    │   ├── Mappers/                            # AutoMapper profiles mapping between Entities and DTOs
    │   ├── Helpers/                            # Shared utility and helper classes
    │   ├── Shared/                             # Standardized OperationResult pattern for error/success handling
    │   ├── DependencyInjection.cs              # Registers application services into the DI container
    │   └── Applications.csproj                 # Applications project configuration file
    │
    ├── Infrastructure/                         # [Layer 3] Data Access & External Services
    │   ├── Data/                               # EF Core database layer
    │   │   ├── UniversityDbContext.cs          # Main EF Core DbContext representing SQL Server tables
    │   │   ├── DbInitializer.cs                # Idempotent database seeder populating initial roles, data, and test users
    │   │   └── Configuration/                  # Fluent API entity configurations (keys, types, cascade rules)
    │   ├── Migrations/                         # SQL Server EF Core database migration files
    │   ├── Repositories/                       # Concrete implementations of repository interfaces
    │   ├── UnitOfWork/                         # Unit of Work implementation coordinating database transactions
    │   ├── Authentication/                     # JWT token generation and BCrypt password hashing services
    │   ├── Logger/                             # Custom application logging implementation
    │   ├── Settings/                           # Strongly-typed configuration models (e.g., JwtSettings)
    │   ├── DependencyInjection.cs              # Registers DbContext (SQL Server), repositories, and auth services
    │   └── Infrastructure.csproj               # Infrastructure project configuration file
    │
    ├── Presentation/                           # [Layer 4] Web API Entry Point
    │   ├── Controllers/                        # REST API endpoints (Auth, Students, Courses, Grades, Plaints, ExamSchedules, etc.)
    │   ├── Controllers/Common/                 # ActionResultExtensions converting Result objects to HTTP status responses
    │   ├── Properties/
    │   │   └── launchSettings.json             # Local server ports (HTTP/HTTPS) and environment profiles
    │   ├── Program.cs                          # Application entry point, middleware, JWT auth, Swagger/Scalar, and auto-seeding
    │   ├── appsettings.json                    # Main configuration file (SQL Server connection string & JWT keys)
    │   ├── appsettings.Development.json        # Development-specific configuration overrides
    │   ├── Presentation.http                   # Built-in HTTP client file for testing endpoints inside Visual Studio
    │   ├── Presentation.sln                    # Visual Studio Solution file linking all projects
    │   └── Presentation.csproj                 # Presentation Web API project configuration file
    │
    └── UnitTests/                              # [Layer 5] Automated Testing Suite
        ├── Services/                           # Unit tests for application services using xUnit & Moq
        ├── Infrastructure.Tests/               # Unit tests for repositories and data access
        └── UnitTests.csproj                    # UnitTests project configuration file
```

---

## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET 9.0 / ASP.NET Core Web API |
| Language | C# 13 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core 9.0 |
| Authentication & Security | JWT Bearer Tokens & BCrypt.Net |
| Object Mapping | AutoMapper |
| Validation | FluentValidation |
| API Documentation | Swashbuckle (Swagger) & Scalar |
| Testing | xUnit, Moq, FluentAssertions |

---

## 🗄️ Database Schema (SQL Server)

The database is automatically generated via EF Core Migrations (`InitialUniversitySchema`) with strict referential integrity (`DeleteBehavior.Restrict` / `SetNull` to prevent cyclical cascade paths).

### 1. Identity, Users & Access Control
- **`countries`** — Country lookup (name, ISO code).
- **`people`** — Base personal profile (first name, last name, DOB, email, phone, address, country).
- **`users`** — Login credentials linked 1-to-1 with people (username, hashed password, active flag).
- **`roles`** — System roles (Admin, DepartmentHead, Faculty, Student, AdmissionsOfficer).
- **`user_roles`** — Many-to-many junction linking users to roles.

### 2. Academic Profiles
- **`students`** — Student records linked to people, with `cgpa`, `degree_type`, `military_status`.
- **`professors`** — Faculty profiles linked to people (employee number, rank, specialization, office).

### 3. Curriculum & Scheduling
- **`programs`** — Academic programs/departments (code, name, duration, fees).
- **`courses`** — Course catalog (code, title, description, credit hours).
- **`semesters`** — Academic terms (term code, term, year, start/end dates).
- **`sections`** — Scheduled course sections linking courses, terms, and instructors.
- **`prerequisites`** — Self-referencing course prerequisite relationships.

### 4. Enrollment, Registration & Grades
- **`enrollments`** — Student enrollment into programs.
- **`registrations`** — Student course section registrations per semester.
- **`grades`** — Student course scores linked to student/course/semester.

### 5. New Features
- **`plaints`** — Grade appeals filed by students (reason, status, admin response, created at).
- **`exam_schedules`** — Exam timetable entries (course, semester, date/time, committee place, seat range).

### 6. Admissions, Services & Finance
- **`service_offers`** — Catalog of university administrative services and fees.
- **`service_applications`** — Applicant requests for university services.
- **`docs_verifications`** — Document verification status and review tracking.
- **`entrance_exams`** — Admission entrance exam schedules and scores.
- **`interviews`** — Admission interview scheduling and evaluation records.
- **`financial_holds`** — Financial restrictions on student accounts.

---

## ⚙️ Getting Started

### Prerequisites
- .NET 9.0 SDK
- Microsoft SQL Server (LocalDB, Express, or Developer Edition)
- Visual Studio 2022 or VS Code

### Installation & Run

Clone the repository:

```bash
git clone [repository-url]
cd university-management-system/smart-university-api
```

Configure Connection String: Update `Presentation/appsettings.json` with your SQL Server connection details:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=UniversityManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Build & Run Application:

```bash
dotnet build
dotnet run --project Presentation
```

Note: On startup, `Program.cs` automatically applies pending EF Core migrations (`MigrateAsync`) and runs `DbInitializer.SeedAsync` to populate the database with initial sample data.

---

## 📚 API Documentation & Swagger Testing

Once the application is running, access the interactive API documentation at:

- **Swagger UI:** https://localhost:7025/swagger (or https://localhost:5001/swagger)
- **Scalar UI:** https://localhost:7025/scalar/v1 (or https://localhost:5001/scalar/v1)

### New Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/plaints` | Submit a grade appeal |
| GET | `/api/plaints/student/{studentId}` | Get a student's appeals |
| PATCH | `/api/plaints/{id}/review` | Review/approve/reject an appeal |
| POST | `/api/exam-schedules` | Create an exam schedule entry |
| GET | `/api/exam-schedules/semester/{semesterId}` | Get exam schedules by semester |

---

## 🔐 Pre-configured Test Credentials (Auto-Seeded)

Use any of the following seeded accounts in `POST /api/auth/login` inside Swagger or Scalar to generate a JWT access token and test protected endpoints:

| Role | Username | Password | Linked Profile / Details |
|------|----------|----------|--------------------------|
| Administrator | admin | Admin123! | System Administrator (admin@university.edu) |
| Faculty / Professor | professor | Prof123! | Prof. Alan Turing (Employee #: P1001) |
| Student | student | Student123! | John Doe (Student #: S202601) |

How to Authenticate in Swagger / Scalar:
1. Open `POST /api/auth/login` and send the JSON body:
   ```json
   {
     "username": "admin",
     "password": "Admin123!"
   }
   ```
2. Copy the `accessToken` from the 200 OK response.
3. Click **Authorize** (in Swagger) or paste the token into the **Bearer Token** field (in Scalar).
4. Test any protected endpoint.

---

## 👥 Credits

- **Backend:** Alaa Mostafa 
- **Backend:** Amr 

---

## 📄 License

This project is licensed under the MIT License. See [LICENSE.txt](LICENSE.txt) for details.

---

*Contact: 3laa.m.zedan@gmail.com*
*Contact:---Amr----
