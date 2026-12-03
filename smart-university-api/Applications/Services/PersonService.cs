using Applications.DTOs.People;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAppLogger _logger;
        private readonly IValidationService _validator;

        public PersonService(IPersonRepository repository, IMapper mapper, IAppLogger logger, IValidationService validationService)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _validator = validationService;
        }
        
        public async Task<OperationResult<PersonResponse>> AddAsync(PersonRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsSuccess)
                return OperationResult<PersonResponse>.Failure(validationResult.Error, validationResult.ErrorType);

            try
            {
                bool isExists = await _repository.DoesExistAsync(request.LastName ?? string.Empty);
                if(isExists)
                    return OperationResult<PersonResponse>.Failure("Person already exists", ErrorType.Conflict);
            
                var person = _mapper.Map<Person>(request);
                await _repository.AddAsync(person);
            
                if (person.Id <= 0)
                    return OperationResult<PersonResponse>.Failure("Failed to create new person record", ErrorType.BadRequest);

                var response = _mapper.Map<PersonResponse>(person);
                return OperationResult<PersonResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error adding new person", ex, new { request });
                return OperationResult<PersonResponse>.Failure("Failed to create person due to a system error", ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult<IReadOnlyCollection<PersonResponse>>> GetListAsync()
        {
            try
            {
                //Refactor later to use AutoMapper Projection when the database grows
                var people = await _repository.GetListAsync();
                if (!people.Any())
                {
                    return OperationResult<IReadOnlyCollection<PersonResponse>>.Failure(
                        "No people records found in the system", ErrorType.NotFound);
                }

                var response = _mapper.Map<IReadOnlyCollection<PersonResponse>>(people);
                return OperationResult<IReadOnlyCollection<PersonResponse>>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving all people", ex);

                return OperationResult<IReadOnlyCollection<PersonResponse>>
                    .Failure("Failed to retrieve people due to a system error", ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult<PersonResponse>> GetByIdAsync(int id)
        {
            if (id <= 0)
                return OperationResult<PersonResponse>.Failure("Invalid person ID provided", ErrorType.BadRequest);

            try
            {
                var person = await _repository.GetByIdAsync(id);
                if (person == null)
                    return OperationResult<PersonResponse>.Failure("Person not found with the specified ID", ErrorType.NotFound);

                var response = _mapper.Map<PersonResponse>(person);
                return OperationResult<PersonResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving student", ex, new { id });
                return OperationResult<PersonResponse>.Failure("Failed to retrieve student due to a system error", ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult<PersonResponse>> GetByNameAsync(string lastName)
        {
            if (string.IsNullOrEmpty(lastName))
                return OperationResult<PersonResponse>.Failure("Last name is required", ErrorType.BadRequest);

            try
            {
                var person = await _repository.GetByNameAsync(lastName);

                if (person == null)
                {
                    return OperationResult<PersonResponse>.Failure(
                        "Person not found with the specified last name", ErrorType.NotFound);
                }

                var response = _mapper.Map<PersonResponse>(person);

                return OperationResult<PersonResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving person", ex, new { lastName });
                return OperationResult<PersonResponse>.Failure("Failed to retrieve person due to a system error",
                    ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult> UpdateAsync(int id, PersonRequest request)
        {
            if (id <= 0)
                return OperationResult.Failure("Invalid person ID provided", ErrorType.BadRequest);
            
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsSuccess)
                return OperationResult<PersonResponse>.Failure(validationResult.Error, validationResult.ErrorType);
            
            try
            {
                var person = await _repository.GetByIdAsync(id);
                if (person == null)
                    return OperationResult.Failure("Person Already Exists", ErrorType.Conflict);

                _mapper.Map(request, person);
                person.Id = id;
                
                bool isUpdated = await _repository.UpdateAsync(person);
                return !isUpdated ? OperationResult.Failure($"Failed to update person", ErrorType.BadRequest) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error updating person", ex, new { request });
                return OperationResult.Failure("Failed to update person due to a system error", ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return OperationResult.Failure("Invalid person ID provided", ErrorType.BadRequest);

            try
            {
                bool isDeleted = await _repository.DeleteAsync(id);
                return !isDeleted ? OperationResult.Failure("Person not found", ErrorType.NotFound) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error deleting person", ex, new { id });
                return OperationResult.Failure("Failed to delete person due to a system error", ErrorType.InternalServerError);
            }

        }

        public async Task<OperationResult> DeleteAsync(string lastName)
        {
            if (string.IsNullOrEmpty(lastName))
                return OperationResult.Failure("Last name is required", ErrorType.BadRequest);

            try
            {
                bool isDeleted = await _repository.DeleteAsync(lastName);
                return !isDeleted ? OperationResult.Failure("Person not found", ErrorType.NotFound) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error deleting person", ex, new { lastName });
                return OperationResult.Failure("Failed to delete person due to a system error", ErrorType.InternalServerError);
            }
        }
    }
}
