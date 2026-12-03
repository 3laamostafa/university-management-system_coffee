using Applications.DTOs.Prerequisite;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Services;
using Applications.Interfaces.UnitOfWork;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using static Applications.Shared.OperationResult;

public class PrerequisiteService : IPrerequisiteService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public PrerequisiteService(IUnitOfWork uow, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<PrerequisiteResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<PrerequisiteResponse>.Failure("Invalid prerequisite ID", ErrorType.BadRequest);

        try
        {
            var prerequisites = await _uow.Prerequisites.GetByIdAsync(id);
            if(prerequisites == null)
                return OperationResult<PrerequisiteResponse>.Failure("Prerequisite not found", ErrorType.NotFound);
            
            var response = _mapper.Map<PrerequisiteResponse>(prerequisites);
            return OperationResult<PrerequisiteResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving prerequisites", ex, new { id });
            return OperationResult<PrerequisiteResponse>.Failure("Failed to retrieve prerequisites", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<IReadOnlyCollection<PrerequisiteResponse>>> GetByCourseIdAsync(int courseId)
    {
        if (courseId <= 0)
            return OperationResult<IReadOnlyCollection<PrerequisiteResponse>>.Failure("Invalid course ID", ErrorType.BadRequest);

        try
        {
            var prerequisites = await _uow.Prerequisites.GetByCourseIdAsync(courseId);
            if(prerequisites == null)
                return OperationResult<IReadOnlyCollection<PrerequisiteResponse>>.Failure("Prerequisite not found", ErrorType.NotFound);
            
            var response = _mapper.Map<IReadOnlyCollection<PrerequisiteResponse>>(prerequisites);
            return OperationResult<IReadOnlyCollection<PrerequisiteResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving prerequisites", ex, new { courseId });
            return OperationResult<IReadOnlyCollection<PrerequisiteResponse>>.Failure(
                "Failed to retrieve prerequisites", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<PrerequisiteResponse>> AddAsync(PrerequisiteRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<PrerequisiteResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var result = await request.ValidateForCourseAsync(_uow);
            if (!result.IsSuccess)
                return OperationResult<PrerequisiteResponse>.Failure(result.Error, result.ErrorType);
            
            var prerequisite = _mapper.Map<Prerequisite>(request);
            int id = await _uow.Prerequisites.AddAsync(prerequisite);
            
            if (id <= 0)
                return OperationResult<PrerequisiteResponse>.Failure("Failed to add prerequisite", ErrorType.BadRequest);

            var response = _mapper.Map<PrerequisiteResponse>(prerequisite);
            return OperationResult<PrerequisiteResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error adding prerequisite", ex, request);
            return OperationResult<PrerequisiteResponse>.Failure("Failed to add prerequisite", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> UpdateAsync(int id, PrerequisiteRequest request)
    {
        if (id <= 0)
            return Failure("Invalid prerequisite ID", ErrorType.BadRequest);

        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var result = await request.ValidateForCourseAsync(_uow);
            if (!result.IsSuccess)
                return Failure(result.Error, result.ErrorType);
            
            var existing = await _uow.Prerequisites.GetByIdAsync(id);
            if (existing == null)
                return Failure("Prerequisite not found", ErrorType.NotFound);

            _mapper.Map(request, existing);
            bool updated = await _uow.Prerequisites.UpdateAsync(existing);
            
            return updated ? Success() : Failure("Failed to update prerequisite", ErrorType.BadRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating prerequisite", ex, new { id, request });
            return Failure("Failed to update prerequisite", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return Failure("Invalid prerequisite ID", ErrorType.BadRequest);

        try
        {
            bool deleted = await _uow.Prerequisites.DeleteAsync(id);
            return deleted ? Success() : Failure("Prerequisite not found", ErrorType.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting prerequisite", ex, new { id });
            return Failure("Failed to delete prerequisite", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> DeleteForCourseAsync(int courseId)
    {
        if (courseId <= 0)
            return Failure("Invalid course ID", ErrorType.BadRequest);

        try
        {
            bool deleted = await _uow.Prerequisites.DeleteForCourseAsync(courseId);
            return deleted ? Success() : Failure("No prerequisites found", ErrorType.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting course prerequisites", ex, new { courseId });
            return Failure("Failed to delete prerequisites", ErrorType.InternalServerError);
        }
    }
}