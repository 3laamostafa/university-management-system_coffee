using Applications.DTOs.ExamSchedule;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Interfaces.UnitOfWork;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class ExamScheduleService : IExamScheduleService
{
    private readonly IExamScheduleRepository _repository;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public ExamScheduleService(IExamScheduleRepository repository, IUnitOfWork uow, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _uow = uow;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<ExamScheduleResponse>> CreateAsync(ExamScheduleRequest request)
    {
        if (request.CourseId <= 0)
            return OperationResult<ExamScheduleResponse>.Failure("Invalid Course ID", ErrorType.BadRequest);

        if (request.SemesterId <= 0)
            return OperationResult<ExamScheduleResponse>.Failure("Invalid Semester ID", ErrorType.BadRequest);

        if (string.IsNullOrWhiteSpace(request.CommitteePlace))
            return OperationResult<ExamScheduleResponse>.Failure("Committee place is required", ErrorType.BadRequest);

        if (string.IsNullOrWhiteSpace(request.SeatRange))
            return OperationResult<ExamScheduleResponse>.Failure("Seat range is required", ErrorType.BadRequest);

        try
        {
            var exists = await _repository.DoesExistAsync(request.CourseId, request.SemesterId);
            if (exists)
                return OperationResult<ExamScheduleResponse>.Failure("Exam schedule already exists for this course and semester", ErrorType.Conflict);

            var schedule = new ExamSchedule
            {
                CourseId = request.CourseId,
                SemesterId = request.SemesterId,
                ExamDate = request.ExamDate,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                CommitteePlace = request.CommitteePlace,
                SeatRange = request.SeatRange
            };

            await _repository.AddAsync(schedule);
            await _uow.CompleteAsync();

            var response = _mapper.Map<ExamScheduleResponse>(schedule);
            return OperationResult<ExamScheduleResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error creating exam schedule", ex, new { request.CourseId, request.SemesterId });
            return OperationResult<ExamScheduleResponse>.Failure("Failed to create exam schedule", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<IReadOnlyCollection<ExamScheduleResponse>>> GetBySemesterIdAsync(int semesterId)
    {
        if (semesterId <= 0)
            return OperationResult<IReadOnlyCollection<ExamScheduleResponse>>.Failure("Invalid Semester ID", ErrorType.BadRequest);

        try
        {
            var schedules = await _repository.GetBySemesterIdAsync(semesterId);
            var response = _mapper.Map<IReadOnlyCollection<ExamScheduleResponse>>(schedules);
            return OperationResult<IReadOnlyCollection<ExamScheduleResponse>>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving exam schedules for semester", ex, new { semesterId });
            return OperationResult<IReadOnlyCollection<ExamScheduleResponse>>.Failure("Failed to retrieve exam schedules", ErrorType.InternalServerError);
        }
    }
}