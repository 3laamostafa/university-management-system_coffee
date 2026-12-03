using Applications.DTOs.ServiceOffer;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class ServiceOfferService : IServiceOfferService
{
    private readonly IServiceOfferRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;
    
    public ServiceOfferService(IServiceOfferRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }
    
    public async Task<OperationResult<IReadOnlyCollection<ServiceOfferResponse>>> GetListAsync()
    {
        try
        {
            var offers = await _repository.GetListAsync();
            if (!offers.Any())
            {
                return OperationResult<IReadOnlyCollection<ServiceOfferResponse>>.Failure(
                    "No service offers found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<ServiceOfferResponse>>(offers);
            return OperationResult<IReadOnlyCollection<ServiceOfferResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all service offers", ex);
            return OperationResult<IReadOnlyCollection<ServiceOfferResponse>>
                .Failure("Failed to retrieve service offers due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult<ServiceOfferResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<ServiceOfferResponse>.Failure("Invalid service offer ID provided", ErrorType.BadRequest);

        try
        {
            var offer = await _repository.GetByIdAsync(id);
            if (offer == null)
                return OperationResult<ServiceOfferResponse>.Failure("Service offer not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<ServiceOfferResponse>(offer);
            return OperationResult<ServiceOfferResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving service offer", ex, new { id });
            return OperationResult<ServiceOfferResponse>.Failure("Failed to retrieve service offer due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ServiceOfferResponse>> AddAsync(ServiceOfferRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<ServiceOfferResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var isExist = await _repository.DoesExistAsync(request.Name ?? string.Empty);
            if (isExist)
                return OperationResult<ServiceOfferResponse>.Failure("Service offer already exists", ErrorType.Conflict);

            var offer = _mapper.Map<ServiceOffer>(request);
            
            int id = await _repository.AddAsync(offer);
            if (id <= 0)
                return OperationResult<ServiceOfferResponse>.Failure("Failed to create new service offer", ErrorType.BadRequest);

            var response = _mapper.Map<ServiceOfferResponse>(offer);
            return OperationResult<ServiceOfferResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new service offer", ex, new { request });
            return OperationResult<ServiceOfferResponse>.Failure("Failed to create service offer due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, ServiceOfferRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var service = await _repository.GetByIdAsync(id);
            if (service == null)
                return OperationResult.Failure("Service offer not found", ErrorType.NotFound);

            _mapper.Map(request, service);
            
            bool isUpdated = await _repository.UpdateAsync(service);
            return !isUpdated ? OperationResult.Failure("Failed to update service offer", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating service offer", ex, new { request });
            return OperationResult.Failure("Failed to update service offer due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid service offer ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Service offer not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting service offer", ex, new { id });
            return OperationResult.Failure("Failed to delete service offer due to a system error", ErrorType.InternalServerError);
        }
    }
}