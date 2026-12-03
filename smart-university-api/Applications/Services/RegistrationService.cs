using Applications.DTOs.Registration;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public RegistrationService(IRegistrationRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<RegistrationResponse>>> GetListAsync()
    {
        try
        {
            var registrations = await _repository.GetListAsync();
            if (!registrations.Any())
                return OperationResult<IReadOnlyCollection<RegistrationResponse>>.Failure("No registrations found", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<RegistrationResponse>>(registrations);
            return OperationResult<IReadOnlyCollection<RegistrationResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving registrations", ex);
            return OperationResult<IReadOnlyCollection<RegistrationResponse>>.Failure(
                "Failed to retrieve registrations", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<RegistrationResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<RegistrationResponse>.Failure("Invalid ID", ErrorType.BadRequest);

        try
        {
            var registration = await _repository.GetByIdAsync(id);
            if (registration == null)
                return OperationResult<RegistrationResponse>.Failure("Registration not found", ErrorType.NotFound);

            var response = _mapper.Map<RegistrationResponse>(registration);
            return OperationResult<RegistrationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving registration", ex, new { id });
            return OperationResult<RegistrationResponse>.Failure(
                "Failed to retrieve registration", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<RegistrationResponse>> AddAsync(RegistrationRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<RegistrationResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var exists = await _repository.DoesExistAsync(
                request.StudentId.Value, request.SectionId.Value, request.SemesterId.Value);
            
            if (exists)
                return OperationResult<RegistrationResponse>.Failure("Registration already exists", ErrorType.Conflict);

            var registration = _mapper.Map<Registration>(request);
            registration.RegistrationDate = DateTime.UtcNow;

            var id = await _repository.AddAsync(registration);
            if (id <= 0)
                return OperationResult<RegistrationResponse>.Failure("Failed to create registration", ErrorType.BadRequest);

            registration = await _repository.GetByIdAsync(id);
            var response = _mapper.Map<RegistrationResponse>(registration);
            return OperationResult<RegistrationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error creating registration", ex, new { request });
            return OperationResult<RegistrationResponse>.Failure(
                "Failed to create registration", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, RegistrationRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return OperationResult.Failure("Registration not found", ErrorType.NotFound);

            _mapper.Map(request, existing);
            var isUpdated = await _repository.UpdateAsync(existing);
            return isUpdated ? OperationResult.Success() : OperationResult.Failure("Failed to update registration", ErrorType.BadRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating registration", ex, new { id, request });
            return OperationResult.Failure("Failed to update registration", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if(id <= 0)
            return OperationResult.Failure("Invalid Registration ID", ErrorType.BadRequest);
        
        try
        {
            var isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Registration not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting registration", ex, new { id });
            return OperationResult.Failure("Failed to delete registration", ErrorType.InternalServerError);
        }
    }
}