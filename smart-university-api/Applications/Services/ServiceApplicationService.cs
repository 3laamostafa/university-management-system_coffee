using Applications.DTOs.ServiceApplication;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class ServiceApplicationService : IServiceApplicationService
{
    private readonly IServiceApplicationRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public ServiceApplicationService(IServiceApplicationRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<ServiceApplicationResponse>>> GetListAsync()
    {
        try
        {
            var applications = await _repository.GetListAsync();
            if (!applications.Any())
            {
                return OperationResult<IReadOnlyCollection<ServiceApplicationResponse>>.Failure(
                    "No service applications found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<ServiceApplicationResponse>>(applications);
            return OperationResult<IReadOnlyCollection<ServiceApplicationResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving service applications", ex);
            return OperationResult<IReadOnlyCollection<ServiceApplicationResponse>>.Failure(
                "Failed to retrieve service applications", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ServiceApplicationResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<ServiceApplicationResponse>.Failure("Invalid application ID", ErrorType.BadRequest);

        try
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null)
                return OperationResult<ServiceApplicationResponse>.Failure("Service application not found", ErrorType.NotFound);

            var response = _mapper.Map<ServiceApplicationResponse>(application);
            return OperationResult<ServiceApplicationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving service application", ex, new { id });
            return OperationResult<ServiceApplicationResponse>.Failure(
                "Failed to retrieve service application", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ServiceApplicationResponse>> GetByPersonIdAsync(int personId)
    {
        if (personId <= 0)
            return OperationResult<ServiceApplicationResponse>.Failure("Invalid person ID", ErrorType.BadRequest);

        try
        {
            var application = await _repository.GetByPersonIdAsync(personId);
            if (application == null)
                return OperationResult<ServiceApplicationResponse>.Failure("Service application not found", ErrorType.NotFound);

            var response = _mapper.Map<ServiceApplicationResponse>(application);
            return OperationResult<ServiceApplicationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving service application", ex, new { personId });
            return OperationResult<ServiceApplicationResponse>.Failure(
                "Failed to retrieve service application", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ServiceApplicationResponse>> AddAsync(ServiceApplicationCreateRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<ServiceApplicationResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var result = await _repository.DoesPersonHaveActiveApplicationsAsync(request.PersonId, request.ServiceOfferId);
            if(result)
                return OperationResult<ServiceApplicationResponse>.Failure(
                    "Person already has an active/incomplete application for this service type", ErrorType.Conflict);
            
            var application = _mapper.Map<ServiceApplication>(request);
            application.ApplicationDate = DateTime.UtcNow;
            application.Status = ApplicationStatus.New;

            int id = await _repository.AddAsync(application);
            if (id <= 0)
                return OperationResult<ServiceApplicationResponse>.Failure("Failed to create application", ErrorType.BadRequest);

            var response = _mapper.Map<ServiceApplicationResponse>(application);
            return OperationResult<ServiceApplicationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error creating service application", ex, new { request });
            return OperationResult<ServiceApplicationResponse>.Failure(
                "Failed to create service application", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, ServiceApplicationUpdateRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var existingApp = await _repository.GetByIdAsync(id);
            if (existingApp == null)
                return OperationResult.Failure("Application not found", ErrorType.NotFound);

            _mapper.Map(request, existingApp);
            bool isUpdated = await _repository.UpdateAsync(existingApp);
            return !isUpdated ? OperationResult.Failure("Failed to update application", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating service application", ex, new { id, request });
            return OperationResult.Failure("Failed to update application", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateStatusAsync(int id, ServiceApplicationUpdateStatusRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null)
                return OperationResult.Failure("Application not found", ErrorType.NotFound);

            application.Status = request.Status.Value;
            bool isUpdated = await _repository.UpdateAsync(application);
            return !isUpdated ? OperationResult.Failure("Failed to update status", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating application status", ex, new { id, status = request });
            return OperationResult.Failure("Failed to update status", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid application ID", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Application not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting service application", ex, new { id });
            return OperationResult.Failure("Failed to delete application", ErrorType.InternalServerError);
        }
    }
}