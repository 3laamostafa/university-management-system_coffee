using Applications.DTOs.ServiceApplication;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IServiceApplicationService
{
    Task<OperationResult<IReadOnlyCollection<ServiceApplicationResponse>>> GetListAsync();
    Task<OperationResult<ServiceApplicationResponse>> GetByIdAsync(int id);
    Task<OperationResult<ServiceApplicationResponse>> GetByPersonIdAsync(int personId);
    Task<OperationResult<ServiceApplicationResponse>> AddAsync(ServiceApplicationCreateRequest request);
    Task<OperationResult> UpdateAsync(int id, ServiceApplicationUpdateRequest request);
    Task<OperationResult> UpdateStatusAsync(int id, ServiceApplicationUpdateStatusRequest request);
    Task<OperationResult> DeleteAsync(int id);
}