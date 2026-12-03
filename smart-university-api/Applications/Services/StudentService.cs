using Applications.DTOs.Student;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public StudentService(IStudentRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<StudentResponse>>> GetListAsync()
    {
        try
        {
            //Refactor later to use AutoMapper Projection when the database grows
            var students = await _repository.GetListAsync();
            if (!students.Any())
            {
                return OperationResult<IReadOnlyCollection<StudentResponse>>.Failure(
                    "No students found in the system", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<StudentResponse>>(students);
            return OperationResult<IReadOnlyCollection<StudentResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all student", ex);

            return OperationResult<IReadOnlyCollection<StudentResponse>>
                .Failure("Failed to retrieve students due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<StudentResponse>> AddAsync(StudentRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<StudentResponse>.Failure(validationResult.Error, validationResult.ErrorType);
            
        try
        {
            var isExist = await _repository.DoesExistAsync(request.PersonId);
            if (isExist)
                return OperationResult<StudentResponse>.Failure("Student already exists", ErrorType.Conflict);

            var student = _mapper.Map<Student>(request);
            student.StudentNumber = student.GenerateUniqueNumber();
                
            int id = await _repository.AddAsync(student);
            if (id <= 0)
                return OperationResult<StudentResponse>.Failure("Failed to create new student record", ErrorType.BadRequest);

            var response = _mapper.Map<StudentResponse>(student);
            return OperationResult<StudentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new student", ex, new { request });
            return OperationResult<StudentResponse>.Failure("Failed to create student due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, StudentRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
                return OperationResult.Failure("Student Not Found", ErrorType.NotFound);

            _mapper.Map(request, student);
            student.Id = id;
                
            bool isUpdated = await _repository.UpdateAsync(student);
            return !isUpdated ? OperationResult.Failure($"Failed to update student", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating student", ex, new { request });
            return OperationResult.Failure("Failed to update student due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid student ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Student not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting student", ex, new { id });
            return OperationResult.Failure("Failed to delete student due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(string studentNumber)
    {
        if (string.IsNullOrEmpty(studentNumber))
            return OperationResult.Failure("Student number is required", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(studentNumber);
            return !isDeleted ? OperationResult.Failure("Student not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting student", ex, new { studentNumber });
            return OperationResult.Failure("Failed to delete student due to a system error", ErrorType.InternalServerError);
        }
    }
        
    public async Task<OperationResult<StudentResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<StudentResponse>.Failure("Invalid student ID provided", ErrorType.BadRequest);

        try
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return OperationResult<StudentResponse>.Failure("Student not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<StudentResponse>(student);
            return OperationResult<StudentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving student", ex, new { id });
            return OperationResult<StudentResponse>.Failure("Failed to retrieve student due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<StudentResponse>> GetByStudentNumberAsync(string studentNumber)
    {
        if (string.IsNullOrEmpty(studentNumber))
            return OperationResult<StudentResponse>.Failure("Student number is required", ErrorType.BadRequest);

        try
        {
            var student = await _repository.GetByStudentNumberAsync(studentNumber);

            if (student == null)
            {
                return OperationResult<StudentResponse>.Failure(
                    "Student not found with the specified last name", ErrorType.NotFound);
            }

            var response = _mapper.Map<StudentResponse>(student);
            return OperationResult<StudentResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving student", ex, new { studentNumber });
            return OperationResult<StudentResponse>.Failure("Failed to retrieve student due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateStudentStatusAsync(int id, UpdateStudentStatusRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return OperationResult.Failure($"Student not found", ErrorType.NotFound);

            student.StudentStatus = request.StudentStatus.Value;
            student.Notes = string.IsNullOrEmpty(request.Notes) ? student.Notes : request.Notes;

            var isUpdated = await _repository.UpdateAsync(student);
            return !isUpdated ? OperationResult.Failure($"Failed to update student status", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            var statusName = request.ToString();
            _logger.LogError("Database error updating student", ex, new { statusName });
            return OperationResult.Failure("Failed to update student due to a system error", ErrorType.InternalServerError);
        }
    }
}