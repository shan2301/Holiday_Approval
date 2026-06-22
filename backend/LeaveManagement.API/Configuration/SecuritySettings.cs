namespace LeaveManagement.API.Configuration;

public class SecuritySettings
{
    public int MaxFailedLoginAttempts { get; set; } = 5;

    public int LockoutMinutes { get; set; } = 15;
}
