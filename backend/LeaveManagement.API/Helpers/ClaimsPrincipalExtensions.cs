using System.Security.Claims;

namespace LeaveManagement.API.Helpers;

public static class ClaimsPrincipalExtensions
{
    public const string RoleClaimType = "role";

    public static IEnumerable<string> GetRoleClaims(
        this ClaimsPrincipal user)
    {
        return user.FindAll(RoleClaimType)
            .Select(x => x.Value);
    }
}
