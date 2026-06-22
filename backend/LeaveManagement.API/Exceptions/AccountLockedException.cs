namespace LeaveManagement.API.Exceptions;

public class AccountLockedException : Exception
{
    public AccountLockedException(
        DateTime lockoutEnd)
        : base(BuildMessage(lockoutEnd))
    {
        LockoutEnd = lockoutEnd;
    }

    public DateTime LockoutEnd { get; }

    private static string BuildMessage(DateTime lockoutEnd)
    {
        var remaining = lockoutEnd - DateTime.UtcNow;

        if (remaining.TotalMinutes < 1)
        {
            return "Account is locked due to too many failed login attempts. "
                + "Please try again shortly.";
        }

        var minutes = (int)Math.Ceiling(
            remaining.TotalMinutes);

        return $"Account is locked due to too many failed login attempts. "
            + $"Please try again in {minutes} minute(s).";
    }
}
