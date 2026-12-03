using Applications.DTOs.Users;
using Applications.Interfaces.Auth;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;

namespace Applications.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher _hasher;
        private readonly IMapper _mapper;
        private readonly IAppLogger _logger;
        private readonly IValidationService _validator;

        public UserService(IUserRepository repository, IAppLogger logger, IMapper mapper, IPasswordHasher hasher, IValidationService validator)
        {
            _repository = repository;
            _mapper = mapper;
            _hasher = hasher;
            _validator = validator;
            _logger = logger;
        }

        public async Task<OperationResult<IReadOnlyCollection<UserResponse>>> GetListAsync()
        {
            try
            {
                //Refactor later to use AutoMapper Projection when the database grows
                var users = await _repository.GetListAsync();
                if (!users.Any())
                {
                    return OperationResult<IReadOnlyCollection<UserResponse>>.Failure(
                        "No users found in the system", ErrorType.NotFound);
                }

                var response = _mapper.Map<IReadOnlyCollection<UserResponse>>(users);
                return OperationResult<IReadOnlyCollection<UserResponse>>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving all users", ex);

                return OperationResult<IReadOnlyCollection<UserResponse>>
                    .Failure("Failed to retrieve users due to a system error", ErrorType.InternalServerError);
            }
        }

        public async Task<OperationResult<UserResponse>> GetByIdAsync(int id)
        {
            if (id <= 0)
                return OperationResult<UserResponse>.Failure("Invalid user ID provided", ErrorType.BadRequest);

            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                    return OperationResult<UserResponse>.Failure("User not found with the specified ID", ErrorType.NotFound);

                var response = _mapper.Map<UserResponse>(user);
                return OperationResult<UserResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving user", ex, new { id });
                return OperationResult<UserResponse>.Failure("Failed to retrieve user due to a system error",
                    ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult<UserResponse>> GetByUsernameAsync(string username)
        {
            if (string.IsNullOrEmpty(username))
                return OperationResult<UserResponse>.Failure("Username is required", ErrorType.BadRequest);

            try
            {
                var student = await _repository.GetByUsernameAsync(username);
                if (student == null)
                    return OperationResult<UserResponse>.Failure("User not found with the specified username", ErrorType.NotFound);

                var response = _mapper.Map<UserResponse>(student);
                return OperationResult<UserResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error retrieving users", ex, new { username });
                return OperationResult<UserResponse>.Failure("Failed to retrieve users due to a system error",
                    ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult<UserResponse>> AddAsync(CreateUserRequest request)
        {
            if (request == default)
                return OperationResult<UserResponse>.Failure("User information is required", ErrorType.BadRequest);
            
            try
            {
                var isExist = await _repository.DoesExistAsync(request.PersonId);
                if (isExist)
                    return OperationResult<UserResponse>.Failure("User already exists", ErrorType.Conflict);

                var user = _mapper.Map<User>(request);
                user.Password = _hasher.HashPassword(request.Password);
                
                int id = await _repository.AddAsync(user);
                if (id <= 0)
                    return OperationResult<UserResponse>.Failure("Failed to create new user record", ErrorType.BadRequest);

                var response = _mapper.Map<UserResponse>(user);
                return OperationResult<UserResponse>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error adding new user", ex, new { request });
                return OperationResult<UserResponse>.Failure("Failed to create user due to a system error",
                    ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return OperationResult.Failure("Invalid user ID provided", ErrorType.BadRequest);

            try
            {
                bool isDeleted = await _repository.DeleteAsync(id);
                return !isDeleted ? OperationResult.Failure("User not found", ErrorType.BadRequest) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error deleting user", ex, new { id });
                return OperationResult.Failure("Failed to delete user due to a system error", ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult> DeleteAsync(string username)
        {
            if (string.IsNullOrEmpty(username))
                return OperationResult.Failure("Username is required", ErrorType.BadRequest);

            try
            {
                bool isDeleted = await _repository.DeleteAsync(username);
                return !isDeleted ? OperationResult.Failure("Username not found", ErrorType.BadRequest) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error deleting user", ex, new { username });
                return OperationResult.Failure("Failed to delete user due to a system error", ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult> UpdateAsync(int id, UpdateUserRequest request)
        {
            if (request == default)
                return OperationResult.Failure("User information is required for update", ErrorType.BadRequest);
            
            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                    return OperationResult.Failure("User not found", ErrorType.NotFound);

                _mapper.Map(request, user);
                
                bool isUpdated = await _repository.UpdateAsync(user);
                return !isUpdated ? OperationResult.Failure($"Failed to update user", ErrorType.BadRequest) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error updating user", ex, new { request });
                return OperationResult.Failure("Failed to update user due to a system error", ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult> ChangePasswordAsync(int id, ChangePasswordRequest request)
        {
            if (id <= 0)
                return OperationResult.Failure("Invalid user ID provided", ErrorType.BadRequest);

            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsSuccess)
                return OperationResult.Failure(validationResult.Error, validationResult.ErrorType);
            
            try
            {
                var user = await _repository.GetByIdAsync(id);
                if (user == null)
                    return OperationResult<UserResponse>.Failure("User not found with the specified ID", ErrorType.NotFound);

                bool isCorrectPassword = _hasher.VerifyPassword(request.CurrentPassword, user.Password);
                if(!isCorrectPassword)
                    return OperationResult.Failure("Incorrect current password", ErrorType.BadRequest);

                user.Password = _hasher.HashPassword(request.NewPassword);
                user.LastLoginAt = DateTime.UtcNow;
                
                bool isUpdated = await _repository.UpdateAsync(user);
                return !isUpdated ? OperationResult.Failure($"Failed to update user password", ErrorType.BadRequest) : OperationResult.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Database error updating user password", ex, new { request });
                return OperationResult.Failure("Failed to update user password due to a system error", ErrorType.InternalServerError);
            }
        }
        public async Task<OperationResult<IReadOnlyCollection<UserResponse>>> GetByRoleAsync(int roleId)
        {
            if (roleId <= 0)
                return OperationResult<IReadOnlyCollection<UserResponse>>.Failure("Invalid role ID", ErrorType.BadRequest);

            try
            {
                var users = await _repository.GetByRoleAsync(roleId);
                if (!users.Any())
                    return OperationResult<IReadOnlyCollection<UserResponse>>.Failure("No users found", ErrorType.NotFound);
                
                var response = _mapper.Map<IReadOnlyCollection<UserResponse>>(users);
                return OperationResult<IReadOnlyCollection<UserResponse>>.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving users by role", ex, new { roleId });
                return OperationResult<IReadOnlyCollection<UserResponse>>.Failure("Failed to retrieve users", ErrorType.InternalServerError);
            }
        }
    }
}
