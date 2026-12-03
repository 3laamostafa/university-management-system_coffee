using Applications.DTOs.UserRole;
using Applications.Helpers;
using Applications.Interfaces.Logger;
using Applications.Interfaces.Repositories;
using Applications.Interfaces.Services;
using Applications.Shared;
using Domain.Enums;

namespace Applications.Services;

public class UserRoleService : IUserRoleService
{
    private readonly IUserRoleRepository _repository;
    private readonly IAppLogger _logger;
    private readonly IValidationService _validator;

    public UserRoleService(IUserRoleRepository repository, IAppLogger logger, IValidationService validator)
    {
        _repository = repository;
        _logger = logger;
        _validator = validator;
    }

    public async Task<OperationResult<UserRoleDto>> AssignRoleAsync(UserRoleDto request)
    {
        if (request.UserId <= 0 || request.RoleId <= 0)
            return OperationResult<UserRoleDto>.Failure("User ID and Role ID must be greater than zero.", ErrorType.BadRequest);

        var userRole = request.FromDto();

        try
        {
            var existingAssignment = await _repository.GetByUserAndRoleAsync(userRole);
            if (existingAssignment != null)
            {
                existingAssignment.IsActive = true;
                await _repository.UpdateAsync(existingAssignment);
                return OperationResult<UserRoleDto>.Success();
            }

            userRole.IsActive = true;
            var response = await _repository.AssignRoleAsync(userRole);
            return OperationResult<UserRoleDto>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error assigning role to user", ex, new { userRole });
            return OperationResult<UserRoleDto>.Failure("An unexpected error occurred while assigning the role to the user.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult> RemoveRoleAsync(UserRoleDto request)
    {
        if (request.UserId <= 0 || request.RoleId <= 0)
            return OperationResult<UserRoleDto>.Failure("User ID and Role ID must be greater than zero.", ErrorType.BadRequest);

        var userRole = request.FromDto();
        
        try
        {
            var role = await _repository.GetByUserAndRoleAsync(userRole);
            if (role == null)
                return OperationResult.Failure("The specified role is not assigned to the user.", ErrorType.NotFound);

            role.IsActive = false;
            await _repository.UpdateAsync(role);
            return OperationResult.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error removing role from user", ex, new { userRole });
            return OperationResult.Failure("An error occurred while trying to remove the role from the user.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> UserHasRoleAsync(UserRoleDto request)
    {
        if (request.UserId <= 0 || request.RoleId <= 0)
            return OperationResult<bool>.Failure("User ID and Role ID must be greater than zero.", ErrorType.BadRequest);

        var userRole = request.FromDto();
        
        try
        {
            bool hasRole = await _repository.UserHasRoleAsync(userRole);
            return !hasRole
                ? OperationResult<bool>.Failure("The user does not have the specified role.", ErrorType.NotFound)
                : OperationResult<bool>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error checking user role", ex, new { userRole });
            return OperationResult<bool>.Failure("An unexpected error occurred while checking the user's role.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<bool>> UserHasRoleAsync(int userId, int roleType)
    {
        if (userId <= 0)
            return OperationResult<bool>.Failure("User ID must be greater than zero", ErrorType.BadRequest);
        
        if (!Enum.IsDefined(typeof(SystemRole), roleType))
            return OperationResult<bool>.Failure("Role must be specified.", ErrorType.BadRequest);
        
        var role = (SystemRole)roleType;
        
        try
        {
            bool hasRole = await _repository.UserHasRoleAsync(userId, role);
            return !hasRole
                ? OperationResult<bool>.Failure("The user does not have the specified role.", ErrorType.NotFound)
                : OperationResult<bool>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error checking user role by enum", ex, new { userId, Role = role.ToString() });
            return OperationResult<bool>.Failure("An unexpected error occurred while checking the user's role by name.", 
                ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<UserRoleDto>> GetByUserAndRoleAsync(UserRoleDto request)
    {
        var validationResult = _validator.Validate(request);
        if (!validationResult.IsSuccess)
            return OperationResult<UserRoleDto>.Failure(validationResult.Error, validationResult.ErrorType);

        var userRole = request.FromDto();

        try
        {
            userRole = await _repository.GetByUserAndRoleAsync(userRole);
            if (userRole == null)
                return OperationResult<UserRoleDto>.Failure("No role assignment found for the specified user and role.", ErrorType.NotFound);

            var response = userRole.ToDto();
            return OperationResult<UserRoleDto>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving user-role mapping", ex, new { userRole });
            return OperationResult<UserRoleDto>.Failure("Failed to retrieve the user-role mapping due to an internal error.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<IReadOnlyCollection<UserRoleDto>>> GetByUserIdAsync(int userId)
    {
        if (userId <= 0)
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure("User ID must be a positive int.", ErrorType.BadRequest);

        try
        {
            var roles = await _repository.GetByUserIdAsync(userId);
            if (!roles.Any())
            {
                return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure(
                    "No roles are currently assigned to this user.", ErrorType.BadRequest);
            }

            var response = roles.Select(x => x.ToDto()).ToList();
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving roles by user ID", ex, new { userId });
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure("An error occurred while retrieving roles for the specified user.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<IReadOnlyCollection<UserRoleDto>>> GetByRoleIdAsync(int roleId)
    {
        if (roleId <= 0)
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure("Role ID must be a positive int.", ErrorType.BadRequest);

        try
        {
            var roles = await _repository.GetByRoleIdAsync(roleId);
            if (!roles.Any())
            {
                return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure(
                    "No users are currently assigned to this role.", ErrorType.BadRequest);
            }

            var response = roles.Select(x => x.ToDto()).ToList();
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving users by role ID", ex, new { roleId });
            return OperationResult<IReadOnlyCollection<UserRoleDto>>.Failure("An internal error occurred while retrieving users by role.", ErrorType.InternalServerError);
        }
    }
    public async Task<OperationResult<IReadOnlyCollection<RoleNameResponse>>> GetUserRoleNamesAsync(int userId)
    {
        if (userId <= 0)
        {
            return OperationResult<IReadOnlyCollection<RoleNameResponse>>.Failure(
                "User ID must be a positive int.", ErrorType.BadRequest);
        }

        try
        {
            var roles = await _repository.GetUserRoleNamesAsync(userId);
            if (!roles.Any())
            {
                return OperationResult<IReadOnlyCollection<RoleNameResponse>>.Failure("", ErrorType.NotFound);
            }

            var response = roles.Select(x => new RoleNameResponse { RoleName = x.ToString() }).ToList();
            
            return !roles.Any()
                ? OperationResult<IReadOnlyCollection<RoleNameResponse>>.Failure("No valid roles found for the specified user.", ErrorType.NotFound)
                : OperationResult<IReadOnlyCollection<RoleNameResponse>>.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving user role names", ex, new { userId });
            return OperationResult<IReadOnlyCollection<RoleNameResponse>>.Failure(
                "An unexpected error occurred while retrieving user role names.", ErrorType.InternalServerError);
        }
    }
}

