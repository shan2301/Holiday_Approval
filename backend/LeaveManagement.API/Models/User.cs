namespace LeaveManagement.API.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; }
        = string.Empty;

    public string LastName { get; set; }
        = string.Empty;

    public string Email { get; set; }
        = string.Empty;

    public string PasswordHash { get; set; }
        = string.Empty;

    public int FailedLoginAttempts { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public int RoleId { get; set; }

    public Role Role { get; set; } = null!;

    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public int? ManagerId { get; set; }

    public User? Manager { get; set; }

    public ICollection<User> TeamMembers { get; set; }
        = new List<User>();

    public ICollection<LeaveRequest> LeaveRequests
        { get; set; } = new List<LeaveRequest>();

    public ICollection<LeaveRequest> ApprovedLeaveRequests
        { get; set; } = new List<LeaveRequest>();

    public ICollection<LeaveBalance> LeaveBalances
        { get; set; } = new List<LeaveBalance>();

    public ICollection<RefreshToken> RefreshTokens
        { get; set; } = new List<RefreshToken>();
}
