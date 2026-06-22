using LeaveManagement.API.DTOs;
using LeaveManagement.API.Helpers;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveRequestsController
    : ControllerBase
{
    private readonly ILeaveRequestService
        _service;

    public LeaveRequestsController(
        ILeaveRequestService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateLeaveRequestDto dto)
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var result =
            await _service.CreateAsync(
                userId,
                dto);

        return Ok(result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyLeaves()
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var result =
            await _service.GetMyLeavesAsync(
                userId);

        return Ok(result);
    }

    [Authorize(Roles = "Manager,HRAdmin")]
    [HttpGet("team")]
    public async Task<IActionResult> GetTeamLeaves()
    {
        var managerId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var result =
            await _service.GetTeamLeavesAsync(
                managerId);

        return Ok(result);
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet("all")]
    public async Task<IActionResult> GetAllLeaves()
    {
        return Ok(
            await _service.GetAllLeavesAsync());
    }

    [Authorize(Roles = "Manager,HRAdmin")]
    [HttpGet("pending")]
    public async Task<IActionResult>
        GetPending()
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        return Ok(
            await _service.GetPendingLeavesAsync(
                userId,
                GetUserRoles()));
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet("pending/hr")]
    public async Task<IActionResult>
        GetPendingHrApprovals()
    {
        var allPending =
            await _service.GetPendingLeavesAsync(
                int.Parse(
                    User.FindFirstValue(
                        ClaimTypes.NameIdentifier)!),
                ["HRAdmin"]);

        return Ok(
            allPending.Where(
                x => x.RequiresHrApproval));
    }

    [Authorize(Roles = "Manager,HRAdmin")]
    [HttpPut("{id}/approve")]
    public async Task<IActionResult>
        Approve(int id)
    {
        var approverId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _service.ApproveAsync(
            id,
            approverId,
            GetUserRoles());

        return Ok("Leave approved");
    }

    [Authorize(Roles = "Manager,HRAdmin")]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult>
        Reject(int id)
    {
        var approverId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _service.RejectAsync(
            id,
            approverId,
            GetUserRoles());

        return Ok("Leave rejected");
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult>
        Cancel(int id)
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _service
            .CancelAsync(id, userId);

        return Ok("Leave cancelled");
    }

    private IEnumerable<string> GetUserRoles()
    {
        return User.GetRoleClaims();
    }
}
