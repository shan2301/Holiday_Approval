using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceCalendarController : ControllerBase
{
    private readonly IAttendanceCalendarService _service;

    public AttendanceCalendarController(
        IAttendanceCalendarService service)
    {
        _service = service;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyCalendar(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var userId = GetUserId();

        return Ok(
            await _service.GetMyCalendarAsync(
                userId,
                startDate,
                endDate));
    }

    [Authorize(Roles = "Manager,HRAdmin")]
    [HttpGet("team")]
    public async Task<IActionResult> GetTeamCalendar(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var managerId = GetUserId();

        return Ok(
            await _service.GetTeamCalendarAsync(
                managerId,
                startDate,
                endDate));
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllCalendar(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        return Ok(
            await _service.GetAllCalendarAsync(
                startDate,
                endDate));
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpPost("mark")]
    public async Task<IActionResult> MarkAttendance(
        MarkAttendanceDto dto)
    {
        await _service.MarkAttendanceAsync(
            dto,
            GetUserId());

        return Ok("Attendance marked");
    }

    private int GetUserId()
    {
        return int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);
    }
}
