namespace LeaveManagement.API.Interfaces;

public interface IJwtService
{
    string GenerateToken(
        int userId,
        string email,
        string role);

    int GetAccessTokenMinutes();
}