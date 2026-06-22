using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(
        IUserService service)
    {
        _service = service;
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users =
            await _service.GetAllUsersAsync();

        return Ok(users);
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserDto dto)
    {
        var user =
            await _service.CreateUserAsync(dto);

        return CreatedAtAction(
            nameof(GetAllUsers),
            new { id = user.Id },
            user);
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpPost("{employeeId}/assign-manager/{managerId}")]
    public async Task<IActionResult> AssignManager(
        int employeeId,
        int managerId)
    {
        await _service.AssignManagerAsync(
            employeeId,
            managerId);

        return Ok("Manager assigned successfully");
    }
}
