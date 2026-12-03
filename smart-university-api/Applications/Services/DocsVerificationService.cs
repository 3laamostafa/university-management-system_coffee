using Applications.DTOs.DocsVerification;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class DocsVerificationService : IDocsVerificationService
{
    private readonly IDocsVerificationRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public DocsVerificationService(IDocsVerificationRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }
    
    public async Task<OperationResult<IReadOnlyCollection<DocsVerificationResponse>>> GetListAsync()
    {
        try
        {
            var verifications = await _repository.GetListAsync();
            if (!verifications.Any())
            {
                return OperationResult<IReadOnlyCollection<DocsVerificationResponse>>.Failure(
                    "No document verifications found", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<DocsVerificationResponse>>(verifications);
            return OperationResult<IReadOnlyCollection<DocsVerificationResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving document verifications", ex);
            return OperationResult<IReadOnlyCollection<DocsVerificationResponse>>.Failure(
                "Failed to retrieve document verifications", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<DocsVerificationResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<DocsVerificationResponse>.Failure("Invalid verification ID", ErrorType.BadRequest);

        try
        {
            var verification = await _repository.GetByIdAsync(id);
            if (verification == null)
                return OperationResult<DocsVerificationResponse>.Failure("Document verification not found", ErrorType.NotFound);

            var response = _mapper.Map<DocsVerificationResponse>(verification);
            return OperationResult<DocsVerificationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving document verification", ex, new { id });
            return OperationResult<DocsVerificationResponse>.Failure(
                "Failed to retrieve document verification", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<DocsVerificationResponse>> GetByPersonIdAsync(int personId)
    {
        if (personId <= 0)
            return OperationResult<DocsVerificationResponse>.Failure("Invalid Person ID", ErrorType.BadRequest);
        
        try
        {
            var verification = await _repository.GetByPersonIdAsync(personId);
            if (verification == null)
            {
                return OperationResult<DocsVerificationResponse>.Failure(
                    $"No document verifications found for person with ID [{personId}]", ErrorType.NotFound);
            }

            var response = _mapper.Map<DocsVerificationResponse>(verification);
            return OperationResult<DocsVerificationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving person's document verifications", ex, new { personId });
            return OperationResult<DocsVerificationResponse>.Failure(
                "Failed to retrieve document verifications", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<DocsVerificationResponse>> CreateAsync(DocsVerificationRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<DocsVerificationResponse>.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var verification = _mapper.Map<DocsVerification>(request);
            
            if(request.SubmissionDate != null)
                verification.SubmissionDate = DateTime.UtcNow;
            
            if(request.Status == null)
                verification.Status = VerificationStatus.Pending;

            int id = await _repository.AddAsync(verification);
            if (id <= 0)
                return OperationResult<DocsVerificationResponse>.Failure("Failed to create document verification", ErrorType.BadRequest);

            var response = _mapper.Map<DocsVerificationResponse>(verification);
            return OperationResult<DocsVerificationResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error creating document verification", ex, new { request });
            return OperationResult<DocsVerificationResponse>.Failure(
                "Failed to create document verification", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> UpdateAsync(int id, DocsVerificationRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var existingVerification = await _repository.GetByIdAsync(id);
            if (existingVerification == null)
                return OperationResult.Failure("Document verification not found", ErrorType.NotFound);

            _mapper.Map(request, existingVerification);

            bool isUpdated = await _repository.UpdateAsync(existingVerification);
            return !isUpdated ? OperationResult.Failure("Failed to update document verification", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating document verification", ex, new { id, request });
            return OperationResult.Failure("Failed to update document verification", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> VerifyDocumentAsync(int id, VerifyDocumentRequest request)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid ID Provided", ErrorType.BadRequest);

        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
            
        try
        {
            var verification = await _repository.GetByIdAsync(id);
            if(verification == null)
                return OperationResult.Failure("No Document Verification Found", ErrorType.NotFound);
            
            verification.VerificationDate = DateTime.UtcNow;
            verification.VerifiedByUserId = request.UserId;
            verification.Status = request.IsApproved != null ? VerificationStatus.Approved : VerificationStatus.Rejected;
            verification.Notes = request.Notes;

            bool isUpdated = await _repository.UpdateAsync(verification);
            return !isUpdated ? OperationResult.Failure("Failed to verify documents", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error verifying documents", ex, new { request });
            return OperationResult.Failure("Failed to verify documents", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid verification ID", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Document verification not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting document verification", ex, new { id });
            return OperationResult.Failure("Failed to delete document verification", ErrorType.InternalServerError);
        }
    }
}