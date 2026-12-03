using Applications.DTOs.Course;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public CourseService(ICourseRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<CourseResponse>>> GetListAsync()
    {
        try
        {
            var courses = await _repository.GetListAsync();
            if (!courses.Any())
                return OperationResult<IReadOnlyCollection<CourseResponse>>.Failure("No courses found", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<CourseResponse>>(courses);
            return OperationResult<IReadOnlyCollection<CourseResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving courses", ex);
            return OperationResult<IReadOnlyCollection<CourseResponse>>.Failure("Failed to retrieve courses", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<CourseResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<CourseResponse>.Failure("Invalid course ID", ErrorType.BadRequest);

        try
        {
            var course = await _repository.GetByIdAsync(id);
            if (course == null)
                return OperationResult<CourseResponse>.Failure("Course not found", ErrorType.NotFound);

            return OperationResult<CourseResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving course", ex, new { id });
            return OperationResult<CourseResponse>.Failure("Failed to retrieve course", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<CourseResponse>> GetByCodeAsync(string code)
    {
        if (string.IsNullOrEmpty(code))
            return OperationResult<CourseResponse>.Failure("Course code is required", ErrorType.BadRequest);

        try
        {
            var course = await _repository.GetByCodeAsync(code);
            if (course == null)
                return OperationResult<CourseResponse>.Failure("Course not found", ErrorType.NotFound);

            return OperationResult<CourseResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving course", ex, new { code });
            return OperationResult<CourseResponse>.Failure("Failed to retrieve course", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<CourseResponse>> AddAsync(CourseRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<CourseResponse>.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var course = _mapper.Map<Course>(request);
            
            if (await _repository.DoesCodeExistAsync(course.Code))
                return OperationResult<CourseResponse>.Failure("Course code already exists", ErrorType.Conflict);

            int id = await _repository.AddAsync(course);
            if (id <= 0)
                return OperationResult<CourseResponse>.Failure("Failed to create course", ErrorType.BadRequest);

            var response = _mapper.Map<CourseResponse>(course);
            return OperationResult<CourseResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error creating course", ex, new { request });
            return OperationResult<CourseResponse>.Failure(
                "Failed to create course", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, CourseRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var existingCourse = await _repository.GetByIdAsync(id);
            if (existingCourse == null)
                return OperationResult.Failure("Course not found", ErrorType.NotFound);

            _mapper.Map(request, existingCourse);

            bool isUpdated = await _repository.UpdateAsync(existingCourse);
            return !isUpdated ? OperationResult.Failure("Failed to update course", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating course", ex, new { id, request });
            return OperationResult.Failure("Failed to update course", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeactivateCourseAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid course ID", ErrorType.BadRequest);

        try
        {
            var course = await _repository.GetByIdAsync(id);
            if (course == null)
                return OperationResult.Failure("Course not found", ErrorType.NotFound);

            course.IsActive = false;
            bool isUpdated = await _repository.UpdateAsync(course);
            
            return !isUpdated ? OperationResult.Failure("Failed to toggle course status", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error toggling course status", ex, new { id });
            return OperationResult.Failure("Failed to toggle course status", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid course ID", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Course not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting course", ex, new { id });
            return OperationResult.Failure("Failed to delete course", ErrorType.InternalServerError);
        }
    }
}