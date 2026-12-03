using Applications.DTOs.Users;
using Applications.Shared;

namespace Applications.Interfaces.Services;

public interface IUserService
{
    Task<OperationResult<UserResponse>> AddAsync(CreateUserRequest request);
    Task<OperationResult> ChangePasswordAsync(int id, ChangePasswordRequest request);
    Task<OperationResult> DeleteAsync(int id);
    Task<OperationResult> DeleteAsync(string username);
    Task<OperationResult<UserResponse>> GetByIdAsync(int id);
    Task<OperationResult<UserResponse>> GetByUsernameAsync(string username);
    Task<OperationResult<IReadOnlyCollection<UserResponse>>> GetListAsync();
    Task<OperationResult> UpdateAsync(int id, UpdateUserRequest request);
    Task<OperationResult<IReadOnlyCollection<UserResponse>>> GetByRoleAsync(int roleId);
}