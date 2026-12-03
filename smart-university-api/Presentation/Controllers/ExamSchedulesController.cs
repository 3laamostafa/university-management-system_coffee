using Applications.DTOs.ExamSchedule;
using Applications.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Common;

namespace Presentation.Controllers;

[ApiController]
[Route("api/exam-schedules")]
public class ExamSchedulesController(IExamScheduleService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] ExamScheduleRequest request)
    {
        var response = await service.CreateAsync(request);
        return response.ToActionResult(nameof(Create), new { id = response.Data?.Id });
    }

    [HttpGet("semester/{semesterId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBySemesterId(int semesterId)
    {
        var response = await service.GetBySemesterIdAsync(semesterId);
        return response.ToActionResult();
    }
}