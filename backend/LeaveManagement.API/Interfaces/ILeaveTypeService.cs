using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface ILeaveTypeService
{
    Task<IEnumerable<LeaveTypeDto>> GetAllAsync();

    Task<LeaveTypeDto> CreateAsync(
        CreateLeaveTypeDto dto);

    Task<LeaveTypeDto> UpdateAsync(
        int id,
        CreateLeaveTypeDto dto);

    Task DeleteAsync(int id);
}
