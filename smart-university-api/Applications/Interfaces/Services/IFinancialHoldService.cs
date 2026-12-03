using Applications.DTOs.FinancialHold;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IFinancialHoldService
{
    Task<OperationResult<IReadOnlyCollection<FinancialHoldResponse>>> GetListAsync();
    Task<OperationResult<FinancialHoldResponse>> GetByIdAsync(int id);
    Task<OperationResult<IReadOnlyCollection<FinancialHoldResponse>>> GetByStudentIdAsync(int studentId);
    Task<OperationResult<FinancialHoldResponse>> AddAsync(FinancialHoldRequest request);
    Task<OperationResult> UpdateAsync(int id, FinancialHoldRequest request);
    Task<OperationResult> ResolveHoldAsync(int id, ResolveRequest request);
    Task<OperationResult> DeleteAsync(int id);
}