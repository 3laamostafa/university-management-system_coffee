using Applications.DTOs.Program;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IProgramService 
{
    Task<OperationResult<IReadOnlyCollection<ProgramResponse>>> GetListAsync();
    Task<OperationResult<ProgramResponse>> GetByIdAsync(int id);
    Task<OperationResult<ProgramResponse>> GetByCodeAsync(string code);
    Task<OperationResult<ProgramResponse>> AddAsync(ProgramRequest request);
    Task<OperationResult> UpdateAsync(int id, ProgramRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> DeleteAsync(string code);
}