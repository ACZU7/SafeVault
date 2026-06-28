using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;

namespace SafeVault.Security;

public static class InputValidator
{
    private static readonly Regex UsernamePattern = new("^[a-zA-Z0-9 _-]{3,50}$", RegexOptions.Compiled);
    private static readonly string[] SqlInjectionIndicators =
    {
        "--", ";--", ";", "/*", "*/", "@@", "char(", "nchar(", "varchar(", "nvarchar(",
        "alter ", "begin ", "cast(", "create ", "cursor ", "declare ", "delete ", "drop ",
        "exec ", "execute ", "fetch ", "insert ", "kill ", "select ", "sys.", "sysobjects",
        "syscolumns", "table ", "update ", " or ", " and ", "' or", "\" or"
    };

    public static bool IsValidUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return false;
        }

        var trimmed = username.Trim();
        return UsernamePattern.IsMatch(trimmed) && !ContainsSqlInjectionPattern(trimmed);
    }

    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var trimmed = email.Trim();
        return trimmed.Length <= 100
            && new EmailAddressAttribute().IsValid(trimmed)
            && !ContainsSqlInjectionPattern(trimmed);
    }

    public static string SanitizeForStorage(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        return input.Trim();
    }

    public static string EncodeForHtml(string? input)
    {
        return HtmlEncoder.Default.Encode(input ?? string.Empty);
    }

    public static bool ContainsSqlInjectionPattern(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var lowered = $" {input.ToLowerInvariant()} ";
        return SqlInjectionIndicators.Any(lowered.Contains);
    }
}
