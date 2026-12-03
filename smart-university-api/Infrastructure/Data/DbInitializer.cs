using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(UniversityDbContext context)
    {
        // 1. Roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new() { Name = SystemRole.Admin, Description = "Full system access" },
                new() { Name = SystemRole.DepartmentHead, Description = "Department head" },
                new() { Name = SystemRole.Faculty, Description = "Faculty member" },
                new() { Name = SystemRole.Student, Description = "Student access" },
                new() { Name = SystemRole.AdmissionsOfficer, Description = "Admissions officer" }
            };
            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // 2. Countries
        if (!await context.Countries.AnyAsync())
        {
            var country = new Country { Name = "United States", Code = "US" };
            await context.Countries.AddAsync(country);
            await context.SaveChangesAsync();
        }

        var defaultCountry = await context.Countries.FirstAsync();
        var adminRole = await context.Roles.FirstAsync(r => r.Name == SystemRole.Admin);
        var studentRole = await context.Roles.FirstAsync(r => r.Name == SystemRole.Student);
        var facultyRole = await context.Roles.FirstAsync(r => r.Name == SystemRole.Faculty);

        // 3. Admin User
        if (!await context.Users.AnyAsync(u => u.Username == "admin"))
        {
            var adminPerson = new Person
            {
                FirstName = "System", LastName = "Administrator", DOB = new DateTime(1985, 5, 12),
                Address = "100 University Ave", PhoneNumber = "555-0100", Email = "admin@university.edu",
                CountryId = defaultCountry.Id
            };
            await context.People.AddAsync(adminPerson);
            await context.SaveChangesAsync();

            var adminUser = new User
            {
                Username = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                PersonId = adminPerson.Id,
                Person = adminPerson,
                IsActive = true
            };
            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();

            await context.UserRoles.AddAsync(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
            await context.SaveChangesAsync();
        }

        // 4. Programs
        if (!await context.Programs.AnyAsync())
        {
            var programs = new List<Program>
            {
                new() { Code = "CS101", Name = "Computer Science", Description = "BSc in Computer Science", MinimumAge = 17, Duration = 4, Fees = 5000m, IsActive = true },
                new() { Code = "EE101", Name = "Electrical Engineering", Description = "BSc in Electrical Engineering", MinimumAge = 17, Duration = 4, Fees = 5200m, IsActive = true }
            };
            await context.Programs.AddRangeAsync(programs);
            await context.SaveChangesAsync();
        }

        // 5. Courses
        if (!await context.Courses.AnyAsync())
        {
            var courses = new List<Course>
            {
                new() { Code = "CS102", Title = "Introduction to Programming", Description = "C# fundamentals", CreditHours = 3, IsActive = true },
                new() { Code = "MATH101", Title = "Calculus I", Description = "Limits and Derivatives", CreditHours = 4, IsActive = true }
            };
            await context.Courses.AddRangeAsync(courses);
            await context.SaveChangesAsync();
        }

        // 6. Semesters
        if (!await context.Semesters.AnyAsync())
        {
            var semester = new Semester
            {
                TermCode = "2026-F", Term = "Fall", Year = 2026,
                StartDate = new DateTime(2026, 9, 1), EndDate = new DateTime(2027, 1, 15),
                RegStartsAt = new DateTime(2026, 8, 1), RegEndsAt = new DateTime(2026, 9, 10),
                IsActive = true
            };
            await context.Semesters.AddAsync(semester);
            await context.SaveChangesAsync();
        }

        var defaultSemester = await context.Semesters.FirstAsync();

        // 7. Professors
        if (!await context.Professors.AnyAsync())
        {
            var profPerson = new Person
            {
                FirstName = "Alan", LastName = "Turing", DOB = new DateTime(1975, 6, 23),
                Address = "200 Faculty Rd", PhoneNumber = "555-0200", Email = "a.turing@university.edu",
                CountryId = defaultCountry.Id
            };
            await context.People.AddAsync(profPerson);
            await context.SaveChangesAsync();

            var professor = new Professor
            {
                EmployeeNumber = "P1001", AcademicRank = AcademicRank.Professor,
                HireDate = new DateTime(2010, 8, 15), Specialization = "Artificial Intelligence",
                OfficeLocation = "Science Building 402", Salary = 95000m, IsActive = true,
                PersonId = profPerson.Id, Person = profPerson
            };
            await context.Professors.AddAsync(professor);
            await context.SaveChangesAsync();

            var profUser = new User
            {
                Username = "professor",
                Password = BCrypt.Net.BCrypt.HashPassword("Prof123!"),
                PersonId = profPerson.Id,
                Person = profPerson,
                IsActive = true
            };
            await context.Users.AddAsync(profUser);
            await context.SaveChangesAsync();
            await context.UserRoles.AddAsync(new UserRole { UserId = profUser.Id, RoleId = facultyRole.Id });
            await context.SaveChangesAsync();
        }

        // 8. Students
        var defaultStudent = await context.Students.FirstOrDefaultAsync();
        if (defaultStudent == null)
        {
            var studentPerson = new Person
            {
                FirstName = "John", LastName = "Doe", DOB = new DateTime(2004, 3, 14),
                Address = "300 Student Way", PhoneNumber = "555-0300", Email = "j.doe@student.university.edu",
                CountryId = defaultCountry.Id
            };
            await context.People.AddAsync(studentPerson);
            await context.SaveChangesAsync();

            var student = new Student
            {
                StudentNumber = "S202601", StudentStatus = StudentStatus.Active,
                Notes = "Dean's list candidate",
                CGPA = 3.75m,
                DegreeType = DegreeType.Bachelor,
                MilitaryStatus = "Exempt",
                PersonId = studentPerson.Id, Person = studentPerson
            };
            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();

            var studentUser = new User
            {
                Username = "student",
                Password = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                PersonId = studentPerson.Id,
                Person = studentPerson,
                IsActive = true
            };
            await context.Users.AddAsync(studentUser);
            await context.SaveChangesAsync();
            await context.UserRoles.AddAsync(new UserRole { UserId = studentUser.Id, RoleId = studentRole.Id });
            await context.SaveChangesAsync();

            defaultStudent = student;
        }

        // 9. Service Offers
        if (!await context.ServiceOffers.AnyAsync())
        {
            var serviceOffers = new List<ServiceOffer>
            {
                new() { Name = "Transcript Request", Description = "Official academic transcript", Fees = 15.00m, IsActive = true },
                new() { Name = "Document Verification", Description = "Verify prior certificates", Fees = 25.00m, IsActive = true },
                new() { Name = "Entrance Exam", Description = "University admission entrance exam", Fees = 50.00m, IsActive = true },
                new() { Name = "Admission Interview", Description = "Faculty admission interview", Fees = 40.00m, IsActive = true }
            };
            await context.ServiceOffers.AddRangeAsync(serviceOffers);
            await context.SaveChangesAsync();
        }

        // 10. Grades (for student)
        if (!await context.Grades.AnyAsync())
        {
            var course = await context.Courses.FirstAsync();
            var grade = new Grade
            {
                StudentId = defaultStudent.Id,
                CourseId = course.Id,
                SemesterId = defaultSemester.Id,
                Score = 92.5m,
                DateRecorded = DateTime.UtcNow,
                Comments = "Excellent performance"
            };
            await context.Grades.AddAsync(grade);
            await context.SaveChangesAsync();
        }

        // 11. Plaints (Grade Appeals)
        if (!await context.Plaints.AnyAsync())
        {
            var grade = await context.Grades.FirstAsync();
            var plaints = new List<Plaint>
            {
                new()
                {
                    StudentId = defaultStudent.Id,
                    GradeId = grade.Id,
                    Reason = "Grade calculation error in final exam",
                    Status = PlaintStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    StudentId = defaultStudent.Id,
                    GradeId = grade.Id,
                    Reason = "Request for re-evaluation of project component",
                    Status = PlaintStatus.Approved,
                    AdminResponse = "Grade updated after re-evaluation",
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                }
            };
            await context.Plaints.AddRangeAsync(plaints);
            await context.SaveChangesAsync();
        }

        // 12. Exam Schedules
        if (!await context.ExamSchedules.AnyAsync())
        {
            var course = await context.Courses.FirstAsync();
            var schedules = new List<ExamSchedule>
            {
                new()
                {
                    CourseId = course.Id,
                    SemesterId = defaultSemester.Id,
                    ExamDate = new DateTime(2027, 1, 15, 10, 0, 0),
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    CommitteePlace = "Main Hall - Room 101",
                    SeatRange = "A1-A50"
                },
                new()
                {
                    CourseId = course.Id,
                    SemesterId = defaultSemester.Id,
                    ExamDate = new DateTime(2027, 1, 16, 14, 0, 0),
                    StartTime = new TimeSpan(14, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    CommitteePlace = "Science Building - Room 205",
                    SeatRange = "B1-B40"
                }
            };
            await context.ExamSchedules.AddRangeAsync(schedules);
            await context.SaveChangesAsync();
        }
    }
}