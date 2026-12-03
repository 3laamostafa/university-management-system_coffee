using Applications.DTOs.ExamSchedule;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IExamScheduleService
{
    Task<OperationResult<ExamScheduleResponse>> CreateAsync(ExamScheduleRequest request);
    Task<OperationResult<IReadOnlyCollection<ExamScheduleResponse>>> GetBySemesterIdAsync(int semesterId);
}