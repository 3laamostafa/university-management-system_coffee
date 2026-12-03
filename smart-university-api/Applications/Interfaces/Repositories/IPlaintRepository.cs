using Applications.Interfaces.Base;
using Domain.Entities;

namespace Applications.Interfaces.Repositories;

public interface IPlaintRepository : IGenericRepository<Plaint>
{
    Task<IReadOnlyCollection<Plaint>> GetByStudentIdAsync(int studentId);
    Task<bool> DoesExistAsync(int studentId, int gradeId);
}
