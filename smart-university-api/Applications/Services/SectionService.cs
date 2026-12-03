using Applications.DTOs.Section;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services;

public class SectionService : ISectionService
{
    private readonly ISectionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public SectionService(ISectionRepository repository, IMapper mapper, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<IReadOnlyCollection<SectionResponse>>> GetListAsync()
    {
        try
        {
            var sections = await _repository.GetListAsync();
            if (!sections.Any())
            {
                return OperationResult<IReadOnlyCollection<SectionResponse>>.Failure(
                    "No sections found in the system", ErrorType.NotFound);
            }

            var response = _mapper.Map<IReadOnlyCollection<SectionResponse>>(sections);
            return OperationResult<IReadOnlyCollection<SectionResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving all sections", ex);
            return OperationResult<IReadOnlyCollection<SectionResponse>>
                .Failure("Failed to retrieve sections due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<SectionResponse>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return OperationResult<SectionResponse>.Failure("Invalid section ID provided", ErrorType.BadRequest);

        try
        {
            var section = await _repository.GetByIdAsync(id);
            if (section == null)
                return OperationResult<SectionResponse>.Failure("Section not found with the specified ID", ErrorType.NotFound);

            var response = _mapper.Map<SectionResponse>(section);
            return OperationResult<SectionResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving section", ex, new { id });
            return OperationResult<SectionResponse>.Failure("Failed to retrieve section due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<SectionResponse>> GetBySectionNumberAsync(string sectionNumber)
    {
        if (string.IsNullOrEmpty(sectionNumber))
            return OperationResult<SectionResponse>.Failure("Section number is required", ErrorType.BadRequest);

        try
        {
            var section = await _repository.GetBySectionNumberAsync(sectionNumber);
            if (section == null)
                return OperationResult<SectionResponse>.Failure(
                    "Section not found with the specified section number", ErrorType.NotFound);

            var response = _mapper.Map<SectionResponse>(section);
            return OperationResult<SectionResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error retrieving section", ex, new { sectionNumber });
            return OperationResult<SectionResponse>.Failure("Failed to retrieve section due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult<SectionResponse>> AddAsync(SectionRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult<SectionResponse>.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var isExist = await _repository.DoesExistAsync(request.SectionNumber ?? string.Empty);
            if (isExist)
                return OperationResult<SectionResponse>.Failure("Section with this number already exists", ErrorType.Conflict);

            var section = _mapper.Map<Section>(request);
            
            int id = await _repository.AddAsync(section);
            if (id <= 0)
                return OperationResult<SectionResponse>.Failure("Failed to create new section record", ErrorType.BadRequest);

            var response = _mapper.Map<SectionResponse>(section);
            return OperationResult<SectionResponse>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error adding new section", ex, new { request });
            return OperationResult<SectionResponse>.Failure("Failed to create section due to a system error",
                ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> UpdateAsync(int id, SectionRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsSuccess)
            return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);

        try
        {
            var section = await _repository.GetByIdAsync(id);
            if (section == null)
                return OperationResult.Failure("Section Not Found", ErrorType.NotFound);

            _mapper.Map(request, section);
            section.Id = id;
            
            bool isUpdated = await _repository.UpdateAsync(section);
            return !isUpdated ? OperationResult.Failure($"Failed to update section", ErrorType.BadRequest) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error updating section", ex, new { request });
            return OperationResult.Failure("Failed to update section due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return OperationResult.Failure("Invalid section ID provided", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(id);
            return !isDeleted ? OperationResult.Failure("Section not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting section", ex, new { id });
            return OperationResult.Failure("Failed to delete section due to a system error", ErrorType.InternalServerError);
        }
    }

    public async Task<OperationResult> DeleteAsync(string sectionNumber)
    {
        if (string.IsNullOrEmpty(sectionNumber))
            return OperationResult.Failure("Section number is required", ErrorType.BadRequest);

        try
        {
            bool isDeleted = await _repository.DeleteAsync(sectionNumber);
            return !isDeleted ? OperationResult.Failure("Section not found", ErrorType.NotFound) : OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Database error deleting section", ex, new { sectionNumber });
            return OperationResult.Failure("Failed to delete section due to a system error", ErrorType.InternalServerError);
        }
    }
}