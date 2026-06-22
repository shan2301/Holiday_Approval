using System.Text.RegularExpressions;

namespace LeaveManagement.API.Helpers;

public static partial class PasswordPolicy
{
  public const string ErrorMessage =
      "Password must be at least 8 characters and include uppercase, lowercase, number, and special character.";

  public static bool IsValid(string? password)
  {
    if (string.IsNullOrWhiteSpace(password)
        || password.Length < 8)
    {
      return false;
    }

    return UppercaseRegex().IsMatch(password)
        && LowercaseRegex().IsMatch(password)
        && DigitRegex().IsMatch(password)
        && SpecialRegex().IsMatch(password);
  }

  [GeneratedRegex(@"[A-Z]")]
  private static partial Regex UppercaseRegex();

  [GeneratedRegex(@"[a-z]")]
  private static partial Regex LowercaseRegex();

  [GeneratedRegex(@"[0-9]")]
  private static partial Regex DigitRegex();

  [GeneratedRegex(@"[^A-Za-z0-9]")]
  private static partial Regex SpecialRegex();
}
