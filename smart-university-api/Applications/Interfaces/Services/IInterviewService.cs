using Applications.DTOs.Interview;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IInterviewService
{
    Task<OperationResult<IReadOnlyCollection<InterviewResponse>>> GetListAsync();
    Task<OperationResult<InterviewResponse>> GetByIdAsync(int id);
    Task<OperationResult<InterviewResponse>> AddAsync(InterviewRequest request);
    Task<OperationResult> UpdateAsync(int id, InterviewRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> CompleteInterviewAsync(int id, CompleteInterviewRequest request);
}