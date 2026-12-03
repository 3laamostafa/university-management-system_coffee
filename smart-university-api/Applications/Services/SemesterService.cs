using Applications.DTOs.Semester;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class SemesterService : ISemesterService
{
    private readonly ISemesterRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public SemesterService(ISemesterRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<SemesterResponse>>> GetListAsync()
    {
        try
        {
            var semesters = await _repository.GetListAsync();
            if (!semesters.Any())
            {
                return OperationResult<IReadOnlyCollection<SemesterResponse>>.Failure("No semesters found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<SemesterResponse>>(semesters);
            return OperationResult<IReadOnlyCollection<SemesterResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving semesters", ex);
            return OperationResult<IReadOnlyCollection<SemesterResponse>>.Failure(
                "Failed to retrieve semesters", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<SemesterResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<SemesterResponse>.Failure("Invalid semester ID", ErrorType.BadRequest);

        try
        {
            var semester = await _repository.GetByIdAsync(id);
            if (semester == null)
                return OperationResult<SemesterResponse>.Failure("Semester not found", ErrorType.NotFound);

            var response = _mapper.Map<SemesterResponse>(semester);
            return OperationResult<SemesterResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving semester", ex, new { id });
            return OperationResult<SemesterResponse>.Failure("Failed to retrieve semester", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<SemesterResponse>> GetByTermCodeAsync(string termCode)
    {
        if (string.IsNullOrEmpty(termCode))
            return OperationResult<SemesterResponse>.Failure("Term code is required", ErrorType.BadRequest);

        try
        {
            var semester = await _repository.GetByTermCodeAsync(termCode);
            if (semester == null)
                return OperationResult<SemesterResponse>.Failure("Semester not found", ErrorType.NotFound);

            var response = _mapper.Map<SemesterResponse>(semester);
            return OperationResult<SemesterResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving semester", ex, new { termCode });
            return OperationResult<SemesterResponse>.Failure("Failed to retrieve semester", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<SemesterResponse>> AddAsync(SemesterRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<SemesterResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        var result = request.GenerateTermCode(); 
        if(!result.IsSuccess || result.Value == null)
            return OperationResult<SemesterResponse>.Failure(result.Error, result.ErrorType);
        
        try
        {
            var existing = await _repository.GetByTermCodeAsync(result.Value);
            if (existing != null)
                return OperationResult<SemesterResponse>.Failure("Semester with this term code already exists", ErrorType.Conflict);

            var semester = _mapper.Map<Semester>(request);
            semester.IsActive = request.IsActive ?? false;
            semester.TermCode = result.Value;
            
            int id = await _repository.AddAsync(semester);
            if (id <= 0)
                return OperationResult<SemesterResponse>.Failure("Failed to create semester", ErrorType.BadRequest);

            var response = _mapper.Map<SemesterResponse>(semester);
            return OperationResult<SemesterResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error creating semester", ex, new { request });
            return OperationResult<SemesterResponse>.Failure("Failed to create semester", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> UpdateAsync(int id, SemesterRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var existingSemester = await _repository.GetByIdAsync(id);
            if (existingSemester == null)
                return OperationResult.Failure("Semester not found", ErrorType.NotFound);
            
            _mapper.Map(request, existingSemester);
            bool isUpdated = await _repository.UpdateAsync(existingSemester);
            return !isUpdated ? OperationResult.Failure("Failed to update semester", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating semester", ex, new { id, request });
            return OperationResult.Failure("Failed to update semester", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> DeactivateSemesterAsync(int id)
    {
        try
        {
            var semester = await _repository.GetByIdAsync(id);
            if (semester == null)
                return OperationResult.Failure("Semester not found", ErrorType.NotFound);

            semester.IsActive = false;
            bool isUpdated = await _repository.UpdateAsync(semester);
            return !isUpdated ? OperationResult.Failure("Failed to deactivate semester", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error toggling semester status", ex, new { id });
            return OperationResult.Failure("Failed to toggle semester status", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid semester ID", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Semester not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting semester", ex, new { id });
            return OperationResult.Failure("Failed to delete semester", ErrorType.InternalServerError);
        }
    }
}