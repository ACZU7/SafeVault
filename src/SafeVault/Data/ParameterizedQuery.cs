namespace SafeVault.Data;

public sealed class ParameterizedQuery
{
    public ParameterizedQuery(string commandText, Dictionary<string, object?> parameters)
    {
        CommandText = commandText;
        Parameters = parameters;
    }

    public string CommandText { get; }
    public Dictionary<string, object?> Parameters { get; }
}
