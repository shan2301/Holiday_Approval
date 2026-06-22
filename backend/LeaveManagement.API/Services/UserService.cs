using LeaveManagement.API.DTOs;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;

namespace LeaveManagement.API.Services;

public class UserService : IUserService
{
    private readonly IGenericRepository<User> _repository;
    private readonly IGenericRepository<Department> _departmentRepository;
    private readonly ILeaveBalanceService _leaveBalanceService;
    private readonly IAuditService _auditService;

    public UserService(
        IGenericRepository<User> repository,
        IGenericRepository<Department> departmentRepository,
        ILeaveBalanceService leaveBalanceService,
        IAuditService auditService)
    {
        _repository = repository;
        _departmentRepository = departmentRepository;
        _leaveBalanceService = leaveBalanceService;
        _auditService = auditService;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllAsync();
        var departments =
            await _departmentRepository.GetAllAsync();

        var departmentLookup = departments.ToDictionary(
            x => x.Id,
            x => x.Name);

        return users.Select(user =>
            MapToDto(user, departmentLookup));
    }

    public async Task<UserDto> CreateUserAsync(
        CreateUserDto dto)
    {
        var email = dto.Email.Trim();

        if (await _repository.FindAsync(
                x => x.Email == email) != null)
        {
            throw new Exception(
                "A user with this email already exists");
        }

        var department =
            await _departmentRepository.GetByIdAsync(
                dto.DepartmentId)
            ?? throw new Exception(
                "Department not found");

        if (dto.ManagerId.HasValue)
        {
            var manager =
                await _repository.GetByIdAsync(
                    dto.ManagerId.Value)
                ?? throw new Exception(
                    "Manager not found");

            if (manager.RoleId != RoleIds.Manager)
            {
                throw new Exception(
                    "Selected manager must have the Manager role");
            }
        }

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                dto.Password),
            RoleId = dto.RoleId,
            DepartmentId = dto.DepartmentId,
            ManagerId = dto.ManagerId,
            IsActive = true
        };

        await _repository.AddAsync(user);
        await _repository.SaveAsync();

        await _leaveBalanceService
            .InitializeBalancesForUserAsync(user.Id);

        await _auditService.LogAsync(
            AuditActions.UserCreated,
            nameof(User),
            user.Id,
            $"Created user {user.Email}");

        return MapToDto(
            user,
            new Dictionary<int, string>
            {
                [department.Id] = department.Name
            });
    }

    public async Task AssignManagerAsync(
        int employeeId,
        int managerId)
    {
        var employee =
            await _repository.GetByIdAsync(employeeId)
            ?? throw new Exception("Employee not found");

        var manager =
            await _repository.GetByIdAsync(managerId)
            ?? throw new Exception("Manager not found");

        employee.ManagerId = manager.Id;

        _repository.Update(employee);
        await _repository.SaveAsync();

        await _auditService.LogAsync(
            AuditActions.ManagerAssigned,
            nameof(User),
            employee.Id,
            $"Assigned manager {manager.Email} to employee {employee.Email}");
    }

    private static UserDto MapToDto(
        User user,
        IReadOnlyDictionary<int, string> departmentLookup)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            RoleId = user.RoleId,
            DepartmentId = user.DepartmentId,
            DepartmentName = departmentLookup.GetValueOrDefault(
                user.DepartmentId,
                string.Empty)
        };
    }
}
