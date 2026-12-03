using Applications.DTOs.Professor;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class ProfessorService : IProfessorService
{
    private readonly IProfessorRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public ProfessorService(IProfessorRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<ProfessorResponse>>> GetListAsync()
    {
        try
        {
            var professors = await _repository.GetListAsync();
            if (!professors.Any())
            {
                return OperationResult<IReadOnlyCollection<ProfessorResponse>>.Failure(
                    "No professors found in the system", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<ProfessorResponse>>(professors);
            return OperationResult<IReadOnlyCollection<ProfessorResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all professors", ex);
            return OperationResult<IReadOnlyCollection<ProfessorResponse>>
                .Failure("Failed to retrieve professors due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProfessorResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<ProfessorResponse>.Failure("Invalid professor ID provided", ErrorType.BadRequest);

        try
        {
            var professor = await _repository.GetByIdAsync(id);
            if (professor == null)
                return OperationResult<ProfessorResponse>.Failure("Professor not found with the specified ID",
                    ErrorType.NotFound);

            var response = _mapper.Map<ProfessorResponse>(professor);
            return OperationResult<ProfessorResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving professor", ex, new { id });
            return OperationResult<ProfessorResponse>.Failure("Failed to retrieve professor due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProfessorResponse>> GetByEmployeeNumberAsync(string employeeNumber)
    {
        if (string.IsNullOrEmpty(employeeNumber))
            return OperationResult<ProfessorResponse>.Failure("Employee number is required", ErrorType.BadRequest);

        try
        {
            var professor = await _repository.GetByEmployeeNumberAsync(employeeNumber);
            if (professor == null)
            {
                return OperationResult<ProfessorResponse>.Failure(
                    "Professor not found with the specified employee number", ErrorType.NotFound);
            }

            var response = _mapper.Map<ProfessorResponse>(professor);
            return OperationResult<ProfessorResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving professor", ex, new { employeeNumber });
            return OperationResult<ProfessorResponse>.Failure("Failed to retrieve professor due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProfessorResponse>> AddAsync(ProfessorRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<ProfessorResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var isExist = await _repository.DoesExistAsync(request.PersonId);
            if (isExist)
                return OperationResult<ProfessorResponse>.Failure("Professor already exists", ErrorType.Conflict);

            var professor = _mapper.Map<Professor>(request);
            professor.EmployeeNumber = professor.GenerateUniqueNumber();
            
            int id = await _repository.AddAsync(professor);
            if (id <= 0)
                return OperationResult<ProfessorResponse>.Failure("Failed to create new professor record", ErrorType.BadRequest);

            var response = _mapper.Map<ProfessorResponse>(professor);
            return OperationResult<ProfessorResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new professor", ex, new { request });
            return OperationResult<ProfessorResponse>.Failure("Failed to create professor due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, ProfessorRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var professor = await _repository.GetByIdAsync(id);
            if (professor == null)
                return OperationResult.Failure("Professor Not Found", ErrorType.NotFound);

            _mapper.Map(request, professor);
            professor.Id = id;
            
            bool isUpdated = await _repository.UpdateAsync(professor);
            return !isUpdated ? OperationResult.Failure($"Failed to update professor", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating professor", ex, new { request });
            return OperationResult.Failure("Failed to update professor due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid professor ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Professor not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting professor", ex, new { id });
            return OperationResult.Failure("Failed to delete professor due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(string employeeNumber)
    {
        if (string.IsNullOrEmpty(employeeNumber))
            return OperationResult.Failure("Employee number is required", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(employeeNumber);
            return !isDeleted ? OperationResult.Failure("Professor not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting professor", ex, new { employeeNumber });
            return OperationResult.Failure("Failed to delete professor due to a system error", ErrorType.InternalServerError);
        }
    }
}