using Applications.DTOs.Professor;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IProfessorService
{
    Task<OperationResult<IReadOnlyCollection<ProfessorResponse>>> GetListAsync();
    Task<OperationResult<ProfessorResponse>> GetByIdAsync(int id);
    Task<OperationResult<ProfessorResponse>> GetByEmployeeNumberAsync(string employeeNumber);
    Task<OperationResult<ProfessorResponse>> AddAsync(ProfessorRequest request);
    Task<OperationResult> UpdateAsync(int id, ProfessorRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> DeleteAsync(string employeeNumber);
}