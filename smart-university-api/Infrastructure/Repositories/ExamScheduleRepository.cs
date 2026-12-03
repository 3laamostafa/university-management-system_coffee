using Applications.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExamScheduleRepository(UniversityDbContext context) : GenericRepository<ExamSchedule>(context), IExamScheduleRepository
{
    public async Task<IReadOnlyCollection<ExamSchedule>> GetBySemesterIdAsync(int semesterId)
    {
        return await _context.ExamSchedules
            .Include(e => e.Course)
            .Include(e => e.Semester)
            .AsNoTracking()
            .Where(e => e.SemesterId == semesterId)
            .ToListAsync();
    }

    public async Task<bool> DoesExistAsync(int courseId, int semesterId)
    {
        return await _context.ExamSchedules.AnyAsync(x => x.CourseId == courseId && x.SemesterId == semesterId);
    }
}