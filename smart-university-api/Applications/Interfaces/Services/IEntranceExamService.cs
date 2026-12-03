using Applications.DTOs.EntranceExam;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IEntranceExamService
{
    Task<OperationResult<IReadOnlyCollection<EntranceExamResponse>>> GetListAsync();
    Task<OperationResult<EntranceExamResponse>> GetByIdAsync(int id);
    Task<OperationResult<EntranceExamResponse>> AddAsync(EntranceExamRequest request);
    Task<OperationResult> UpdateAsync(int id, EntranceExamRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> UpdateStudentScoreAsync(int id, UpdateScoreRequest score);
    Task<OperationResult> UpdateScoreCriteriaAsync(int id, UpdateScoreCriteriaRequest request);
    Task<OperationResult> CancelExamAsync(int id, string? notes);
}