using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto> CreateAsync(
        CreateDepartmentDto dto);
}
