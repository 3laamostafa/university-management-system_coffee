using Applications.DTOs.Plaint;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Interfaces.UnitOfWork;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class PlaintService : IPlaintService
{
    private readonly IPlaintRepository _repository;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public PlaintService(IPlaintRepository repository, IUnitOfWork uow, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<PlaintResponse>> CreateAsync(PlaintRequest request)
    {
        if (request.StudentId <= 0)
            return OperationResult<PlaintResponse>.Failure("Invalid Student ID", ErrorType.BadRequest);

        if (request.GradeId <= 0)
            return OperationResult<PlaintResponse>.Failure("Invalid Grade ID", ErrorType.BadRequest);

        if (string.IsNullOrWhiteSpace(request.Reason))
            return OperationResult<PlaintResponse>.Failure("Reason is required", ErrorType.BadRequest);

        try
        {
            var exists = await _repository.DoesExistAsync(request.StudentId, request.GradeId);
            if (exists)
                return OperationResult<PlaintResponse>.Failure("Plaint already exists for this grade", ErrorType.Conflict);

            var plaint = new Plaint
            {
                StudentId = request.StudentId,
                GradeId = request.GradeId,
                Reason = request.Reason,
                Status = PlaintStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(plaint);
            await _uow.CompleteAsync();

            var response = _mapper.Map<PlaintResponse>(plaint);
            return OperationResult<PlaintResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error creating plaint", ex, new { request.StudentId, request.GradeId });
            return OperationResult<PlaintResponse>.Failure("Failed to create plaint", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<IReadOnlyCollection<PlaintResponse>>> GetByStudentIdAsync(int studentId)
    {
        if (studentId <= 0)
            return OperationResult<IReadOnlyCollection<PlaintResponse>>.Failure("Invalid Student ID", ErrorType.BadRequest);

        try
        {
            var plaints = await _repository.GetByStudentIdAsync(studentId);
            var response = _mapper.Map<IReadOnlyCollection<PlaintResponse>>(plaints);
            return OperationResult<IReadOnlyCollection<PlaintResponse>>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving plaints for student", ex, new { studentId });
            return OperationResult<IReadOnlyCollection<PlaintResponse>>.Failure("Failed to retrieve plaints", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> ReviewAsync(int id, PlaintReviewRequest request)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid Plaint ID", ErrorType.BadRequest);

        try
        {
            var plaint = await _repository.GetByIdAsync(id);
            if (plaint == null)
                return OperationResult.Failure("Plaint not found", ErrorType.NotFound);

            plaint.Status = request.Status;
            plaint.AdminResponse = request.AdminResponse;

            await _repository.UpdateAsync(plaint);
            await _uow.CompleteAsync();

            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error reviewing plaint", ex, new { id });
            return OperationResult.Failure("Failed to review plaint", ErrorType.InternalServerError);
        }
    }
}