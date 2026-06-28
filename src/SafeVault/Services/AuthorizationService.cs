using SafeVault.Models;

namespace SafeVault.Services;

public sealed class AuthorizationService
{
    public bool CanAccess(User? user, string feature)
    {
        if (user is null || string.IsNullOrWhiteSpace(feature))
        {
            return false;
        }

        return feature.ToLowerInvariant() switch
        {
            "admindashboard" => IsInRole(user, "admin"),
            "financialrecords" => IsInRole(user, "admin") || IsInRole(user, "finance"),
            "userprofile" => IsInRole(user, "admin") || IsInRole(user, "finance") || IsInRole(user, "user"),
            _ => false
        };
    }

    private static bool IsInRole(User user, string role)
    {
        return string.Equals(user.Role, role, StringComparison.OrdinalIgnoreCase);
    }
}
