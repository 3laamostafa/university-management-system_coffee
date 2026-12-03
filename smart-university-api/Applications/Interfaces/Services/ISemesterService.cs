using Applications.DTOs.Semester;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface ISemesterService
{
    Task<OperationResult<IReadOnlyCollection<SemesterResponse>>> GetListAsync();
    Task<OperationResult<SemesterResponse>> GetByIdAsync(int id);
    Task<OperationResult<SemesterResponse>> GetByTermCodeAsync(string termCode);
    Task<OperationResult<SemesterResponse>> AddAsync(SemesterRequest request);
    Task<OperationResult> UpdateAsync(int id, SemesterRequest request);
    Task<OperationResult> DeactivateSemesterAsync(int id);
    Task<OperationResult> DeleteAsync(int id);
}