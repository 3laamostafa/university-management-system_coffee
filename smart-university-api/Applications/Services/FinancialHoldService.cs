using Applications.DTOs.FinancialHold;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Services;
using Applications.Interfaces.UnitOfWork;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class FinancialHoldService : IFinancialHoldService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger; 
    private readonly IValidationService _validator;

    public FinancialHoldService(IUnitOfWork uow, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<FinancialHoldResponse>>> GetListAsync()
    {
        try
        {
            var holds = await _uow.FinancialHolds.GetListAsync();
            if(!holds.Any())
                return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Failure("No holds were found", ErrorType.NotFound);
            
            var response = _mapper.Map<IReadOnlyCollection<FinancialHoldResponse>>(holds);
            return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all financial holds", ex);
            return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Failure(
                "Failed to retrieve financial holds", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<FinancialHoldResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<FinancialHoldResponse>.Failure("Invalid Financial Hold  ID", ErrorType.BadRequest);

        try
        {
            var hold = await _uow.FinancialHolds.GetByIdAsync(id);
            if (hold == null)
                return OperationResult<FinancialHoldResponse>.Failure("Financial hold not found", ErrorType.NotFound);

            var response =  _mapper.Map<FinancialHoldResponse>(hold);
            return OperationResult<FinancialHoldResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving financial hold", ex, new { id });
            return OperationResult<FinancialHoldResponse>.Failure(
                "Failed to retrieve financial hold", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<IReadOnlyCollection<FinancialHoldResponse>>> GetByStudentIdAsync(int studentId)
    {
        if (studentId <= 0)
            return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Failure("Invalid student ID", ErrorType.BadRequest);

        try
        {
            var holds = await _uow.FinancialHolds.GetByStudentIdAsync(studentId);
            if(!holds.Any())
                return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Failure("No holds were found", ErrorType.NotFound);
            
            var response = _mapper.Map<IReadOnlyCollection<FinancialHoldResponse>>(holds);
            return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving financial holds by student ID", ex, new { studentId });
            return OperationResult<IReadOnlyCollection<FinancialHoldResponse>>.Failure(
                "Failed to retrieve student holds", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<FinancialHoldResponse>> AddAsync(FinancialHoldRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<FinancialHoldResponse>.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var result = await request.ValidateFinancialHoldRequestAsync(_uow);
            if (!result.IsSuccess)
                return OperationResult<FinancialHoldResponse>.Failure(result.Error, result.ErrorType);
            
            var hold = _mapper.Map<FinancialHold>(request);
            hold.DatePlaced = DateTime.UtcNow;
            hold.IsActive = true;

            var id = await _uow.FinancialHolds.AddAsync(hold);
            if(id <= 0)
                return OperationResult<FinancialHoldResponse>.Failure("Failed to add a financial hold", ErrorType.BadRequest);
            
            var response = _mapper.Map<FinancialHoldResponse>(hold);
            return OperationResult<FinancialHoldResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding financial hold", ex, new { request });
            return OperationResult<FinancialHoldResponse>.Failure("Failed to create financial hold",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, FinancialHoldRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var result = await request.ValidateFinancialHoldRequestAsync(_uow);
            if (!result.IsSuccess)
                return OperationResult<FinancialHoldResponse>.Failure(result.Error, result.ErrorType);

            var existingHold = await _uow.FinancialHolds.GetByIdAsync(id);
            if (existingHold == null)
                return OperationResult.Failure("Hold not found", ErrorType.NotFound);

            _mapper.Map(request, existingHold);
            existingHold.Id = id;
            
            bool isUpdated = await _uow.FinancialHolds.UpdateAsync(existingHold);
            return !isUpdated ? OperationResult.Failure("Failed to update the financial hold", ErrorType.BadRequest) 
                : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating financial hold", ex, new { id, request });
            return OperationResult.Failure("Failed to update financial hold", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> ResolveHoldAsync(int id, ResolveRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
        
        try
        {
            var hold = await _uow.FinancialHolds.GetByIdAsync(id);
            if (hold == null)
                return OperationResult.Failure("Hold not found", ErrorType.NotFound);

            if (string.IsNullOrWhiteSpace(request.ResolutionNotes))
                return OperationResult.Failure("Resolution notes are required", ErrorType.BadRequest);
                    
            if (request.ResolvedByUserId <= 0)
                return OperationResult.Failure("A valid user ID is required to resolve the hold.", ErrorType.BadRequest);
            
            hold.DateResolved = DateTime.UtcNow;
            hold.ResolutionNotes = request.ResolutionNotes;
            hold.ResolvedByUserId = request.ResolvedByUserId;
            hold.IsActive = false;
            
            bool isUpdated = await _uow.FinancialHolds.UpdateAsync(hold);
            return !isUpdated ? OperationResult.Failure("Failed to resolve the financial hold", ErrorType.BadRequest) 
                : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error resolving financial hold", ex, new { id, request });
            return OperationResult.Failure("Failed to resolve hold", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult<FinancialHoldResponse>.Failure("Invalid Financial Hold ID", ErrorType.BadRequest);
        
        try
        {
            var isDeleted = await _uow.FinancialHolds.DeleteAsync(id);
            return isDeleted ? OperationResult.Success() : OperationResult.Failure("Hold not found", ErrorType.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting financial hold", ex, new { id });
            return OperationResult.Failure("Failed to delete financial hold", ErrorType.InternalServerError);
        }
    }
}