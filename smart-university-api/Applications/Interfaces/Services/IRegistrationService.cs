using Applications.DTOs.Registration;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IRegistrationService
{
    Task<OperationResult<IReadOnlyCollection<RegistrationResponse>>> GetListAsync();
    Task<OperationResult<RegistrationResponse>> GetByIdAsync(int id);
    Task<OperationResult<RegistrationResponse>> AddAsync(RegistrationRequest request);
    Task<OperationResult> UpdateAsync(int id, RegistrationRequest request);
    Task<OperationResult> DeleteAsync(int id);
}