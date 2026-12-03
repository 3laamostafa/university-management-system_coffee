using Applications.DTOs.Program;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class ProgramService : IProgramService
{
    private readonly IProgramRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public ProgramService(IProgramRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<ProgramResponse>>> GetListAsync()
    {
        try
        {
            var programs = await _repository.GetListAsync();
            if (!programs.Any())
            {
                return OperationResult<IReadOnlyCollection<ProgramResponse>>.Failure("No programs found in the system", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<ProgramResponse>>(programs);
            return OperationResult<IReadOnlyCollection<ProgramResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all programs", ex);
            return OperationResult<IReadOnlyCollection<ProgramResponse>>
                .Failure("Failed to retrieve programs due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProgramResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<ProgramResponse>.Failure("Invalid program ID provided", ErrorType.BadRequest);

        try
        {
            var program = await _repository.GetByIdAsync(id);
            if (program == null)
                return OperationResult<ProgramResponse>.Failure("Program not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<ProgramResponse>(program);
            return OperationResult<ProgramResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving program", ex, new { id });
            return OperationResult<ProgramResponse>.Failure("Failed to retrieve program due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProgramResponse>> GetByCodeAsync(string code)
    {
        if (string.IsNullOrEmpty(code))
            return OperationResult<ProgramResponse>.Failure("Program code is required", ErrorType.BadRequest);

        try
        {
            var program = await _repository.GetByCodeAsync(code);
            if (program == null)
                return OperationResult<ProgramResponse>.Failure("Program not found with the specified code", ErrorType.NotFound);

            var response = _mapper.Map<ProgramResponse>(program);
            return OperationResult<ProgramResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving program", ex, new { code });
            return OperationResult<ProgramResponse>.Failure("Failed to retrieve program due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<ProgramResponse>> AddAsync(ProgramRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<ProgramResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var isExist = await _repository.DoesExistAsync(request.Code ?? string.Empty);
            if (isExist)
                return OperationResult<ProgramResponse>.Failure("Program with this code already exists", ErrorType.Conflict);

            var program = _mapper.Map<Program>(request);
            
            int id = await _repository.AddAsync(program);
            if (id <= 0)
                return OperationResult<ProgramResponse>.Failure("Failed to create new program record", ErrorType.BadRequest);

            var response = _mapper.Map<ProgramResponse>(program);
            return OperationResult<ProgramResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new program", ex, new { request });
            return OperationResult<ProgramResponse>.Failure("Failed to create program due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, ProgramRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var program = await _repository.GetByIdAsync(id);
            if (program == null)
                return OperationResult.Failure("Program Not Found", ErrorType.NotFound);

            _mapper.Map(request, program);
            program.Id = id;
            
            bool isUpdated = await _repository.UpdateAsync(program);
            return !isUpdated ? OperationResult.Failure($"Failed to update program", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating program", ex, new { request });
            return OperationResult.Failure("Failed to update program due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid program ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Program not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting program", ex, new { id });
            return OperationResult.Failure("Failed to delete program due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(string code)
    {
        if (string.IsNullOrEmpty(code))
            return OperationResult.Failure("Program code is required", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(code);
            return !isDeleted ? OperationResult.Failure("Program not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting program", ex, new { code });
            return OperationResult.Failure("Failed to delete program due to a system error", ErrorType.InternalServerError);
        }
    }
}