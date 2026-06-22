using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveTypesController : ControllerBase
{
    private readonly ILeaveTypeService _service;

    public LeaveTypesController(
        ILeaveTypeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateLeaveTypeDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CreateLeaveTypeDto dto)
    {
        var result =
            await _service.UpdateAsync(id, dto);

        return Ok(result);
    }

    [Authorize(Roles = "HRAdmin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok("Leave type deactivated");
    }
}
