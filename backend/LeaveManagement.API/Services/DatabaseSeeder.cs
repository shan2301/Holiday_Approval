using LeaveManagement.API.Configuration;
using LeaveManagement.API.Data;
using LeaveManagement.API.Interfaces;
using LeaveManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LeaveManagement.API.Services;

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly SeedSettings _settings;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApplicationDbContext context,
        IOptions<SeedSettings> settings,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (!_settings.Enabled)
            return;

        await SeedRolesAsync();

        var department =
            await EnsureDepartmentAsync(
                _settings.DefaultDepartmentName);

        await EnsureAdminUserAsync(department.Id);
    }

    private async Task SeedRolesAsync()
    {
        if (await _context.Roles.AnyAsync())
            return;

        await _context.Database.ExecuteSqlRawAsync(
            """
            SET IDENTITY_INSERT Roles ON;

            INSERT INTO Roles (Id, Name) VALUES
            (1, 'Employee'),
            (2, 'Manager'),
            (3, 'HRAdmin');

            SET IDENTITY_INSERT Roles OFF;
            """);

        _logger.LogInformation("Seeded system roles");
    }

    private async Task<Department> EnsureDepartmentAsync(
        string departmentName)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(x => x.Name == departmentName);

        if (department != null)
            return department;

        department = new Department
        {
            Name = departmentName
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created department {DepartmentName}",
            departmentName);

        return department;
    }

    private async Task EnsureAdminUserAsync(
        int departmentId)
    {
        if (string.IsNullOrWhiteSpace(_settings.AdminEmail)
            || string.IsNullOrWhiteSpace(_settings.AdminPassword))
        {
            _logger.LogWarning(
                "Admin seed skipped: AdminEmail or AdminPassword not configured");

            return;
        }

        var email = _settings.AdminEmail.Trim();

        if (await _context.Users.AnyAsync(
                x => x.Email == email))
        {
            return;
        }

        var admin = new User
        {
            FirstName = _settings.AdminFirstName,
            LastName = _settings.AdminLastName,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                _settings.AdminPassword),
            RoleId = RoleIds.HRAdmin,
            DepartmentId = departmentId,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        _context.Users.Add(admin);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Created admin user {Email}",
            email);
    }
}
