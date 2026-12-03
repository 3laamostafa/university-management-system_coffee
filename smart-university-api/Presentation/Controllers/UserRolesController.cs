using Applications.DTOs.UserRole;
using Applications.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Common;

namespace Presentation.Controllers;

[ApiController]
[Route("api/user-roles")]
[Authorize(Roles = "Admin")]
public class UserRolesController(IUserRoleService service) : ControllerBase
{
    [HttpPost("assign")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AssignRole(UserRoleDto request)
    {
        var response = await service.AssignRoleAsync(request);
        return response.ToActionResult(nameof(GetByUserAndRole),
            new { userId = response.Value.UserId, roleId = response.Value.RoleId });
    }

    [HttpDelete("remove")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveRole(UserRoleDto request)
    {
        var response = await service.RemoveRoleAsync(request);
        return response.ToActionResult();
    }

    [HttpPost("has-role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UserHasRole(UserRoleDto request)
    {
        var response = await service.UserHasRoleAsync(request);
        return response.ToActionResult();
    }

    [HttpGet("has-role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UserHasRole(int userId, int roleType)
    {
        var response = await service.UserHasRoleAsync(userId, roleType);
        return response.ToActionResult();
    }

    [HttpPost("by-user-and-role")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByUserAndRole(UserRoleDto request)
    {
        var response = await service.GetByUserAndRoleAsync(request);
        return response.ToActionResult();
    }

    [HttpGet("by-user/{userId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByUserId(int userId)
    {
        var response = await service.GetByUserIdAsync(userId);
        return response.ToActionResult();
    }

    [HttpGet("by-role/{roleId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByRoleId(int roleId)
    {
        var response = await service.GetByRoleIdAsync(roleId);
        return response.ToActionResult();
    }

    [HttpGet("role-names/{userId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUserRoleNames(int userId)
    {
        var response = await service.GetUserRoleNamesAsync(userId);
        return response.ToActionResult();
    }
}