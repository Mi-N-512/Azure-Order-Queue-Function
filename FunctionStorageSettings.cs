using System;
public static class FunctionStorageSettings
{
    public static string Require(string key)
    {
        string value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(value) || value.StartsWith("REPLACE", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Set " + key + " in your own local.settings.json or Function App settings.");
        return value;
    }
}
