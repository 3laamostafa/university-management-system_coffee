using Applications.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PlaintRepository(UniversityDbContext context) : GenericRepository<Plaint>(context), IPlaintRepository
{
    public async Task<IReadOnlyCollection<Plaint>> GetByStudentIdAsync(int studentId)
    {
        return await _context.Plaints
            .Include(p => p.Student)
            .Include(p => p.Grade)
            .AsNoTracking()
            .Where(p => p.StudentId == studentId)
            .ToListAsync();
    }

    public async Task<bool> DoesExistAsync(int studentId, int gradeId)
    {
        return await _context.Plaints.AnyAsync(x => x.StudentId == studentId && x.GradeId == gradeId);
    }
}