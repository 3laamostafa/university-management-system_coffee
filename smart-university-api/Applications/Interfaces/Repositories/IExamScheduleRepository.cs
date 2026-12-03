using Applications.Interfaces.Base;
using Domain.Entities;

namespace Applications.Interfaces.Repositories;

public interface IExamScheduleRepository : IGenericRepository<ExamSchedule>
{
    Task<IReadOnlyCollection<ExamSchedule>> GetBySemesterIdAsync(int semesterId);
    Task<bool> DoesExistAsync(int courseId, int semesterId);
}