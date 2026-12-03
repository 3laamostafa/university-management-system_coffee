using Applications.DTOs.Grade;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public GradeService(IGradeRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetListAsync()
    {
        try
        {
            var grades = await _repository.GetListAsync();
            if (!grades.Any())
                return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure("No grades found", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<GradeResponse>>(grades);
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving grades", ex);
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure(
                "Failed to retrieve grades", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<GradeResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<GradeResponse>.Failure("Invalid grade ID", ErrorType.BadRequest);

        try
        {
            var grade = await _repository.GetByIdAsync(id);
            if (grade == null)
                return OperationResult<GradeResponse>.Failure("Grade not found", ErrorType.NotFound);

            var response = _mapper.Map<GradeResponse>(grade);
            return OperationResult<GradeResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving grade", ex, new { id });
            return OperationResult<GradeResponse>.Failure(
                "Failed to retrieve grade", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetByStudentIdAsync(int studentId)
    {
        if (studentId <= 0)
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure("Invalid Student ID", ErrorType.BadRequest);

        try
        {
            var grades = await _repository.GetByStudentIdAsync(studentId);
            if (!grades.Any())
                return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure("No grades found for student", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<GradeResponse>>(grades);
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving student grades", ex, new { studentId });
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure(
                "Failed to retrieve student grades", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<IReadOnlyCollection<GradeResponse>>> GetByCourseIdAsync(int courseId)
    {
        if (courseId <= 0)
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure(
                "Invalid course ID", ErrorType.BadRequest);

        try
        {
            var grades = await _repository.GetByCourseIdAsync(courseId);
            if (!grades.Any())
                return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure("No grades found for course", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<GradeResponse>>(grades);
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving course grades", ex, new { courseId });
            return OperationResult<IReadOnlyCollection<GradeResponse>>.Failure(
                "Failed to retrieve course grades", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<GradeResponse>> AddAsync(GradeRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<GradeResponse>.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            bool exist = await _repository.DoesExistAsync(request.StudentId.Value, request.CourseId.Value, request.SemesterId.Value);
            if(exist)
                return OperationResult<GradeResponse>.Failure("Grade already exists", ErrorType.Conflict);
            
            var grade = _mapper.Map<Grade>(request);
            var id = await _repository.AddAsync(grade);
            
            if (id <= 0)
                return OperationResult<GradeResponse>.Failure("Failed to create grade", ErrorType.BadRequest);

            grade = await _repository.GetByIdAsync(id);
            var response = _mapper.Map<GradeResponse>(grade);
            return OperationResult<GradeResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error creating grade", ex, new { request });
            return OperationResult<GradeResponse>.Failure("Failed to create grade", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, GradeRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var grade = await _repository.GetByIdAsync(id);
            if (grade == null)
                return OperationResult.Failure("Grade not found", ErrorType.NotFound);

            _mapper.Map(request, grade);
            var isUpdated = await _repository.UpdateAsync(grade);
            return isUpdated ? OperationResult.Success() : OperationResult.Failure("Grade update failed", ErrorType.BadRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating grade", ex, new { id, request });
            return OperationResult.Failure("Failed to update grade", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid grade ID", ErrorType.BadRequest);

        try
        {
            var isDeleted = await _repository.DeleteAsync(id);
            return isDeleted ? OperationResult.Success() : OperationResult.Failure("Grade not found", ErrorType.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error deleting grade", ex, new { id });
            return OperationResult.Failure("Failed to delete grade", ErrorType.InternalServerError);
        }
    }
}