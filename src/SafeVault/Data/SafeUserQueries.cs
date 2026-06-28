namespace SafeVault.Data;

public static class SafeUserQueries
{
    public static ParameterizedQuery FindUserByUsername(string username)
    {
        return new ParameterizedQuery(
            "SELECT UserID, Username, Email, PasswordHash, Role FROM Users WHERE Username = @Username;",
            new Dictionary<string, object?>
            {
                ["@Username"] = username
            });
    }

    public static ParameterizedQuery InsertUser(string username, string email, string passwordHash, string role)
    {
        return new ParameterizedQuery(
            "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@Username, @Email, @PasswordHash, @Role);",
            new Dictionary<string, object?>
            {
                ["@Username"] = username,
                ["@Email"] = email,
                ["@PasswordHash"] = passwordHash,
                ["@Role"] = role
            });
    }
}
