using Applications.DTOs;
using Applications.DTOs.UserRole;
using Applications.Shared;
using Domain.Enums;

namespace Applications.Interfaces.Services;

public interface IUserRoleService
{
    Task<OperationResult<UserRoleDto>> AssignRoleAsync(UserRoleDto userRoleDto);
    Task<OperationResult> RemoveRoleAsync(UserRoleDto userRoleDto);
    Task<OperationResult<bool>> UserHasRoleAsync(UserRoleDto userRoleDto);
    Task<OperationResult<bool>> UserHasRoleAsync(int userId, int roleType);
    Task<OperationResult<UserRoleDto>> GetByUserAndRoleAsync(UserRoleDto userRoleDto);
    Task<OperationResult<IReadOnlyCollection<UserRoleDto>>> GetByUserIdAsync(int userId);
    Task<OperationResult<IReadOnlyCollection<UserRoleDto>>> GetByRoleIdAsync(int roleId);
    Task<OperationResult<IReadOnlyCollection<RoleNameResponse>>> GetUserRoleNamesAsync(int userId);
}