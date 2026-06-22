namespace LeaveManagement.API.Configuration;

public class SeedSettings
{
    public bool Enabled { get; set; } = true;

    public string AdminEmail { get; set; } = string.Empty;

    public string AdminPassword { get; set; } = string.Empty;

    public string AdminFirstName { get; set; } = "System";

    public string AdminLastName { get; set; } = "Administrator";

    public string DefaultDepartmentName { get; set; } = "Administration";
}
