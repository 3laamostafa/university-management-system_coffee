using Applications.DTOs.EntranceExam;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class EntranceExamService : IEntranceExamService
{
    private readonly IEntranceExamRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;
    
    public EntranceExamService(IEntranceExamRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }
    
    public async Task<OperationResult<IReadOnlyCollection<EntranceExamResponse>>> GetListAsync()
    {
        try
        {
            var exams = await _repository.GetListAsync();
            if (!exams.Any())
            {
                return OperationResult<IReadOnlyCollection<EntranceExamResponse>>.Failure(
                    "No entrance exams found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<EntranceExamResponse>>(exams);
            return OperationResult<IReadOnlyCollection<EntranceExamResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all entrance exams", ex);
            return OperationResult<IReadOnlyCollection<EntranceExamResponse>>
                .Failure("Failed to retrieve entrance exams due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult<EntranceExamResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<EntranceExamResponse>.Failure("Invalid entrance exam ID provided", ErrorType.BadRequest);

        try
        {
            var exam = await _repository.GetByIdAsync(id);
            if (exam == null)
                return OperationResult<EntranceExamResponse>.Failure("Entrance exam not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<EntranceExamResponse>(exam);
            return OperationResult<EntranceExamResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving entrance exam", ex, new { id });
            return OperationResult<EntranceExamResponse>.Failure("Failed to retrieve entrance exam due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<EntranceExamResponse>> AddAsync(EntranceExamRequest request)
    {
        if (request == default)
            return OperationResult<EntranceExamResponse>.Failure("Entrance exam information is required", ErrorType.BadRequest);
        
        try
        {
            var exam = _mapper.Map<EntranceExam>(request);
            
            int id = await _repository.AddAsync(exam);
            if (id <= 0)
                return OperationResult<EntranceExamResponse>.Failure("Failed to create new entrance exam", ErrorType.BadRequest);
            
            var response = _mapper.Map<EntranceExamResponse>(exam);
            return OperationResult<EntranceExamResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new entrance exam", ex, new { request });
            return OperationResult<EntranceExamResponse>.Failure("Failed to create entrance exam due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, EntranceExamRequest request)
    {
        if (request == default)
            return OperationResult.Failure("Entrance exam information is required", ErrorType.BadRequest);

        try
        {
            var exam = await _repository.GetByIdAsync(id);
            if (exam == null)
                return OperationResult.Failure("Entrance exam not found", ErrorType.NotFound);

            _mapper.Map(request, exam);
            
            if (exam.Score.HasValue && exam.ExamStatus != ExamStatus.Scored)
            {
                exam.ExamStatus = ExamStatus.Scored;
                exam.IsPassed = exam.Score >= exam.PassingScore;
            }
       
            bool isUpdated = await _repository.UpdateAsync(exam);
            return !isUpdated ? OperationResult.Failure("Failed to update entrance exam", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating entrance exam", ex, new { request });
            return OperationResult.Failure("Failed to update entrance exam due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid entrance exam ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Entrance exam not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting entrance exam", ex, new { id });
            return OperationResult.Failure("Failed to delete entrance exam due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult> UpdateScoreCriteriaAsync(int id, UpdateScoreCriteriaRequest request)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid entrance exam ID provided", ErrorType.BadRequest);
     
        if(request == default)
            return OperationResult.Failure("Score data is required", ErrorType.BadRequest);
        
        if (request.MaxScore <= 0)
            return OperationResult.Failure("Invalid max score provided", ErrorType.BadRequest);
        
        if (request.PassingScore <= 0)
            return OperationResult.Failure("Invalid passing score provided", ErrorType.BadRequest);

        try
        {
            var exam = await _repository.GetByIdAsync(id);
            if (exam == null)
                return OperationResult.Failure("Entrance exam not found", ErrorType.NotFound);

            exam.MaxScore = request.MaxScore;
            exam.PassingScore = request.PassingScore;
            
            bool isUpdated = await _repository.UpdateAsync(exam);
            return !isUpdated ? OperationResult.Failure("Failed to update entrance exam score", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating entrance exam score", ex, new { id, request });
            return OperationResult.Failure("Failed to update entrance exam score due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult> UpdateStudentScoreAsync(int id, UpdateScoreRequest request)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid entrance exam ID provided", ErrorType.BadRequest);
     
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var exam = await _repository.GetByIdAsync(id);
            if (exam == null)
                return OperationResult.Failure("Entrance exam not found", ErrorType.NotFound);

            exam.Score = request.Score;
            exam.ExamStatus = ExamStatus.Scored;
            exam.IsPassed = request.Score >= exam.PassingScore;
            exam.Notes = request.Notes;
            
            bool isUpdated = await _repository.UpdateAsync(exam);
            return !isUpdated ? OperationResult.Failure("Failed to update entrance exam score", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating entrance exam score", ex, new { id, request.Score });
            return OperationResult.Failure("Failed to update entrance exam score due to a system error", ErrorType.InternalServerError);
        }
    }
    
    public async Task<OperationResult> CancelExamAsync(int id, string? notes)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid entrance exam ID provided", ErrorType.BadRequest);
     
        try
        {
            var exam = await _repository.GetByIdAsync(id);
            if (exam == null)
                return OperationResult.Failure("Entrance exam not found", ErrorType.NotFound);

            exam.ExamStatus = ExamStatus.Cancelled;
            exam.PaidFees = 0;
            exam.Notes = notes;
            exam.IsPassed = null;
            exam.Score = null;
            
            bool isUpdated = await _repository.UpdateAsync(exam);
            return !isUpdated ? OperationResult.Failure("Failed to update entrance exam score", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating entrance exam score", ex, new { id, notes });
            return OperationResult.Failure("Failed to update entrance exam score due to a system error", ErrorType.InternalServerError);
        }
    }
}