using LeaveManagement.API.DTOs;

namespace LeaveManagement.API.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();

    Task<UserDto> CreateUserAsync(
        CreateUserDto dto);

    Task AssignManagerAsync(
        int employeeId,
        int managerId);
}
