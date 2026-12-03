using Applications.DTOs.Enrollment;
using Applications.Interfaces.Repositories;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Services;
using Applications.Interfaces.UnitOfWork;

namespace Applications.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public EnrollmentService(IUnitOfWork uow, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<EnrollmentResponse>>> GetListAsync()
    {
        try
        {
            var enrollments = await _uow.Enrollments.GetListAsync();
            if (!enrollments.Any())
            {
                return OperationResult<IReadOnlyCollection<EnrollmentResponse>>.Failure(
                    "No enrollments found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<EnrollmentResponse>>(enrollments);
            return OperationResult<IReadOnlyCollection<EnrollmentResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving enrollments", ex);
            return OperationResult<IReadOnlyCollection<EnrollmentResponse>>.Failure(
                "Failed to retrieve enrollments", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<EnrollmentResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<EnrollmentResponse>.Failure("Invalid enrollment ID", ErrorType.BadRequest);

        try
        {
            var enrollment = await _uow.Enrollments.GetByIdAsync(id);
            if (enrollment == null)
                return OperationResult<EnrollmentResponse>.Failure("Enrollment not found", ErrorType.NotFound);

            var response = _mapper.Map<EnrollmentResponse>(enrollment);
            return OperationResult<EnrollmentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving enrollment", ex, new { id });
            return OperationResult<EnrollmentResponse>.Failure(
                "Failed to retrieve enrollment", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<EnrollmentResponse>> GetByStudentIdAsync(int studentId)
    {
        if (studentId <= 0)
            return OperationResult<EnrollmentResponse>.Failure("Invalid student ID", ErrorType.BadRequest);

        try
        {
            var enrollment = await _uow.Enrollments.GetByStudentIdAsync(studentId);
            if (enrollment == null)
                return OperationResult<EnrollmentResponse>.Failure("Enrollment not found for this student", ErrorType.NotFound);

            var response = _mapper.Map<EnrollmentResponse>(enrollment);
            return OperationResult<EnrollmentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving enrollment by student", ex, new { studentId });
            return OperationResult<EnrollmentResponse>.Failure(
                "Failed to retrieve enrollment", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<EnrollmentResponse>> AddAsync(EnrollmentRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<EnrollmentResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var canStudentEnroll  = await request.ValidateForEnrollmentAsync(_uow);
        
            if (!canStudentEnroll .IsSuccess)
                return OperationResult<EnrollmentResponse>.Failure(canStudentEnroll.Error, canStudentEnroll.ErrorType);
            
            var enrollment = _mapper.Map<Enrollment>(request);
            enrollment.EnrollmentDate = DateTime.UtcNow;

            int id = await _uow.Enrollments.AddAsync(enrollment);
            if (id <= 0)
                return OperationResult<EnrollmentResponse>.Failure("Failed to create enrollment", ErrorType.BadRequest);

            var response = _mapper.Map<EnrollmentResponse>(enrollment);
            return OperationResult<EnrollmentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error creating enrollment", ex, new { request });
            return OperationResult<EnrollmentResponse>.Failure("Failed to create enrollment", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, EnrollmentRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var existingEnrollment = await _uow.Enrollments.GetByIdAsync(id);
            if (existingEnrollment == null)
                return OperationResult.Failure("Enrollment not found", ErrorType.NotFound);

            // Validate relationships if they're being updated
            if (request.StudentId.HasValue || request.ProgramId.HasValue || request.ServiceApplicationId.HasValue)
            {
                var prerequisiteResult = await request.ValidatePrerequisitesAsync(_uow);
                
                if (!prerequisiteResult.IsSuccess)
                    return OperationResult.Failure(prerequisiteResult.Error, prerequisiteResult.ErrorType);
            }

            _mapper.Map(request, existingEnrollment);
            existingEnrollment.Id = id;
            bool isUpdated = await _uow.Enrollments.UpdateAsync(existingEnrollment);
            return !isUpdated ? OperationResult.Failure("Failed to update enrollment", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating enrollment", ex, new { id, request });
            return OperationResult.Failure("Failed to update enrollment", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid enrollment ID", ErrorType.BadRequest);
        
        try
        {
            bool isDeleted = await _uow.Enrollments.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Enrollment not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting enrollment", ex, new { id });
            return OperationResult.Failure("Failed to delete enrollment", ErrorType.InternalServerError);
        }
    }
}