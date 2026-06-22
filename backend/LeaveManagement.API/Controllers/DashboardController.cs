using LeaveManagement.API.Helpers;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(
        IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var userId = GetUserId();
        var roles = GetUserRoles();

        return Ok(
            await _service.GetSummaryAsync(
                userId,
                roles));
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet("utilization")]
    public async Task<IActionResult> GetUtilization()
    {
        return Ok(await _service.GetUtilizationAsync());
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports()
    {
        return Ok(await _service.GetReportsAsync());
    }

    [HttpGet("upcoming-leaves")]
    public async Task<IActionResult> GetUpcomingLeaves(
        [FromQuery] int days = 30)
    {
        if (days < 1 || days > 365)
            return BadRequest(
                "Days must be between 1 and 365");

        var userId = GetUserId();
        var roles = GetUserRoles();

        return Ok(
            await _service.GetUpcomingLeavesAsync(
                userId,
                roles,
                days));
    }

    private int GetUserId()
    {
        return int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);
    }

    private IEnumerable<string> GetUserRoles()
    {
        return User.GetRoleClaims();
    }
}
