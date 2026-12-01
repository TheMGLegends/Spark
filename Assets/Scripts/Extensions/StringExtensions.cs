using System.Text.RegularExpressions;

public static class StringExtensions
{
    public static string SplitCamelCase(this string input)
    {
        if (string.IsNullOrEmpty(input)) { return input; }

        return Regex.Replace(input, "([a-z])([A-Z])|([A-Z])([A-Z][a-z])", "$1$3 $2$4");
    }
}
