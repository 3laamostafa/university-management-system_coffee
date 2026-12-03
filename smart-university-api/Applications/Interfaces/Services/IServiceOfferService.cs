using Applications.DTOs.ServiceOffer;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IServiceOfferService
{
    Task<OperationResult<IReadOnlyCollection<ServiceOfferResponse>>> GetListAsync();
    Task<OperationResult<ServiceOfferResponse>> GetByIdAsync(int id);
    Task<OperationResult<ServiceOfferResponse>> AddAsync(ServiceOfferRequest request);
    Task<OperationResult> UpdateAsync(int id, ServiceOfferRequest request);
    Task<OperationResult> DeleteAsync(int id);
}