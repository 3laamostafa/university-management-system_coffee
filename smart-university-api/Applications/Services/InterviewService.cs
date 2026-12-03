using Applications.DTOs.Interview;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class InterviewService : IInterviewService
{
    private readonly IInterviewRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;
    
    public InterviewService(IInterviewRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }
    
    public async Task<OperationResult<IReadOnlyCollection<InterviewResponse>>> GetListAsync()
    {
        try
        {
            var interviews = await _repository.GetListAsync();
            if (!interviews.Any())
                return OperationResult<IReadOnlyCollection<InterviewResponse>>.Failure("No interviews found", ErrorType.NotFound);

            var response = _mapper.Map<IReadOnlyCollection<InterviewResponse>>(interviews);
            return OperationResult<IReadOnlyCollection<InterviewResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all interviews", ex);
            return OperationResult<IReadOnlyCollection<InterviewResponse>>
                .Failure("Failed to retrieve interviews due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult<InterviewResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<InterviewResponse>.Failure("Invalid interview ID provided", ErrorType.BadRequest);

        try
        {
            var interview = await _repository.GetByIdAsync(id);
            if (interview == null)
                return OperationResult<InterviewResponse>.Failure("Interview not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<InterviewResponse>(interview);
            return OperationResult<InterviewResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving interview", ex, new { id });
            return OperationResult<InterviewResponse>.Failure("Failed to retrieve interview due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<InterviewResponse>> AddAsync(InterviewRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<InterviewResponse>.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var interview = _mapper.Map<Interview>(request);
        
            // Set default fee if not provided
            if (interview.PaidFees == 0)
                interview.PaidFees = 40.00m;
            
            int id = await _repository.AddAsync(interview);
            if (id <= 0)
                return OperationResult<InterviewResponse>.Failure("Failed to create new interview", ErrorType.BadRequest);

            var response = _mapper.Map<InterviewResponse>(interview);
            return OperationResult<InterviewResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new interview", ex, new { request });
            return OperationResult<InterviewResponse>.Failure("Failed to create interview due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, InterviewRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var interview = await _repository.GetByIdAsync(id);
            if (interview == null)
                return OperationResult.Failure("Interview not found", ErrorType.NotFound);

            _mapper.Map(request, interview);
            bool isUpdated = await _repository.UpdateAsync(interview);
            return !isUpdated ? OperationResult.Failure("Failed to update interview", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating interview", ex, new { request });
            return OperationResult.Failure("Failed to update interview due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid interview ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Interview not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting interview", ex, new { id });
            return OperationResult.Failure("Failed to delete interview due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> CompleteInterviewAsync(int id, CompleteInterviewRequest request)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid interview ID provided", ErrorType.BadRequest);
        
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var interview = await _repository.GetByIdAsync(id);
            if (interview == null)
                return OperationResult.Failure("Interview not found", ErrorType.NotFound);

            interview.EndTime = request.EndTime;
            interview.IsApproved = request.IsApproved;
            interview.Recommendation = request.Recommendation;
            
            bool isUpdated = await _repository.UpdateAsync(interview);
            return !isUpdated ? OperationResult.Failure("Failed to complete interview", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error completing interview", ex, new { id });
            return OperationResult.Failure("Failed to complete interview due to a system error", ErrorType.InternalServerError);
        }
    }
}