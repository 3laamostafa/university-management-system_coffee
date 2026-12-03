using Applications.DTOs;
using Applications.Shared;
using Domain.Enums;

namespace Applications.Interfaces.Services;

public interface IRoleService
{
    Task<OperationResult<RoleDto>> GetByIdAsync(int id);
    Task<OperationResult<RoleDto>> GetByRoleAsync(int roleType);
    Task<OperationResult<IReadOnlyCollection<RoleDto>>> GetListAsync();
    Task<OperationResult<RoleDto>> AddAsync(RoleDto request);
    Task<OperationResult> UpdateAsync(int id, RoleDto request);
    Task<OperationResult> DeleteAsync(int id);
}