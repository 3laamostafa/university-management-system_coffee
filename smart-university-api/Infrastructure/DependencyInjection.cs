using System.Text;
using Applications.Interfaces.Auth;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.UnitOfWork;
using Infrastructure.Authentication;
using Infrastructure.Data;
using Infrastructure.Logger;
using Infrastructure.Repositories;
using Infrastructure.Settings;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(options =>
        {
            options.Secret = configuration["JWT_SECRET_KEY"] ?? "your-jwt-secret-key-minimum-32-characters-long";
            options.Issuer = configuration["JWT_ISSUER"] ?? "UniversityApp";
            options.Audience = configuration["JWT_AUDIENCE"] ?? "UniversityUsers";
            options.LifeTime = int.TryParse(configuration["JWT_ACCESS_TOKEN_LIFETIME_MINUTES"], out var lifetime) ? lifetime : 15;
            options.RefreshTokenLifeTime = int.TryParse(configuration["JWT_REFRESH_TOKEN_LIFETIME_DAYS"], out var refreshLifetime) ? refreshLifetime : 7;
        });

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<UniversityDbContext>(options => options.UseSqlServer(connectionString));

        var jwtSecret = configuration["JWT_SECRET_KEY"] ?? "your-jwt-secret-key-minimum-32-characters-long";
        var jwtIssuer = configuration["JWT_ISSUER"] ?? "UniversityApp";
        var jwtAudience = configuration["JWT_AUDIENCE"] ?? "UniversityUsers";

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = jwtAudience,
                ValidIssuer = jwtIssuer,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAppLogger, AppLogger>();

        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProfessorRepository, ProfessorRepository>();
        services.AddScoped<IServiceOfferRepository, ServiceOfferRepository>();
        services.AddScoped<IProgramRepository, ProgramRepository>();
        services.AddScoped<IServiceApplicationRepository, ServiceApplicationRepository>();
        services.AddScoped<IDocsVerificationRepository, DocsVerificationRepository>();
        services.AddScoped<IEntranceExamRepository, EntranceExamRepository>();
        services.AddScoped<IInterviewRepository, InterviewRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IPrerequisiteRepository, PrerequisiteRepository>();
        services.AddScoped<ISectionRepository, SectionRepository>();
        services.AddScoped<IRegistrationRepository, RegistrationRepository>();
        services.AddScoped<IGradeRepository, GradeRepository>();
        services.AddScoped<IFinancialHoldRepository, FinancialHoldRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPlaintRepository, PlaintRepository>();
        services.AddScoped<IExamScheduleRepository, ExamScheduleRepository>();

        services.AddScoped<IUnitOfWork, Infrastructure.UnitOfWork.UnitOfWork>();

        return services;
    }
}
