# 🎓 Smart University API (.NET 9 Backend)

RESTful Backend API for the **Smart University Management System**, built with **Clean Architecture**, **.NET 9.0**, **Entity Framework Core**, and **Microsoft SQL Server**.

## 👨‍💻 Backend Team & Ownership
- **Alaa Mostafa (علاء)** — Backend Developer
- **Amr (عمرو)** — Backend Collaborator

## 🚀 Current Status (v3 Branch)
- Core Clean Architecture layers (`Domain`, `Applications`, `Infrastructure`, `Presentation`, `UnitTests`) are implemented and building cleanly.
- Database schema, SQL Server migrations, and idempotent seeding (`DbInitializer`) are active.
- Core modules implemented: Authentication (JWT + BCrypt), Students, Professors, Courses, Semesters, Sections, Enrollments, Registrations, Grades, Plaints, and Exam Schedules.

## 🔜 Next Steps (Roadmap)
- [ ] **Smart Attendance Module:** QR Code / PIN generation per lecture session with geolocation validation.
- [ ] **Real-time Attendance Sync:** SignalR Hub + Redis backplane integration.
- [ ] **API Contract Alignment:** Finalizing integration DTOs with Frontend and Mobile teams.


## 🔐 Test Accounts (Auto-Seeded)
| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `Admin123!` |
| Professor | `professor` | `Prof123!` |
| Student | `student` | `Student123!` |

## 📚 API Documentation
After running `dotnet run --project Presentation`:
- **Swagger UI:** `/swagger`
- **Scalar UI:** `/scalar/v1`

## 📝 Changelog
- **v3:** Added dedicated API documentation inside `smart-university-api`, reviewed Docker setup, and organized roadmap tasks.
- **v2:** Migrated database to SQL Server, added `Plaints` & `ExamSchedules` modules, and extended `Student` profile (`CGPA`, `DegreeType`, `MilitaryStatus`).
- **v1:** Initial Clean Architecture solution setup.
















- Updated project overview and backend ownership details (Alaa Mostafa & Amr).
- Aligned database and architecture notes with .NET 9.0 Clean Architecture and SQL Server.
- Documented current progress, new modules (Plaints, ExamSchedules, Student profile extensions), and upcoming roadmap items.
- Cleaned up contact/path formatting and test credentials reference.