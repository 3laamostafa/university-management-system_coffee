using Applications.DTOs.Plaint;
using Applications.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Common;

namespace Presentation.Controllers;

[ApiController]
[Route("api/plaints")]
public class PlaintsController(IPlaintService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PlaintRequest request)
    {
        var response = await service.CreateAsync(request);
        return response.ToActionResult(nameof(Create), new { id = response.Data?.Id });
    }

    [HttpGet("student/{studentId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByStudentId(int studentId)
    {
        var response = await service.GetByStudentIdAsync(studentId);
        return response.ToActionResult();
    }

    [HttpPatch("{id:int}/review")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Review(int id, [FromBody] PlaintReviewRequest request)
    {
        var response = await service.ReviewAsync(id, request);
        return response.ToActionResult();
    }
}