namespace ST10467724_POE_ChatBot.Config.Validation;

/// <summary>
/// Provides shared guard and validation helpers used by configuration validators.
/// </summary>
/// <author>Tristan Brand</author>
internal static class ValidateHelpers
{
    private static readonly HashSet<string> SupportedActions =
    [
        "GetCurrentTime",
        "GetHelp"
    ];

    internal static void ValidateNotNullOrEmpty(string value, string fieldName)
    {
        if (string.IsNullOrEmpty(value))
            throw new InvalidOperationException($"{fieldName} cannot be null or empty.");
    }

    internal static void ValidatePositive(int value, string fieldName)
    {
        if (value <= 0)
            throw new InvalidOperationException($"{fieldName} must be a positive integer.");
    }

    internal static bool IsValidHexColor(string color)
    {
        if (string.IsNullOrEmpty(color) || color[0] != '#' || color.Length != 7)
            return false;

        for (int i = 1; i < color.Length; i++)
        {
            if (!Uri.IsHexDigit(color[i]))
                return false;
        }
        return true;
    }

    internal static void ValidateColor(string color, string fieldName)
    {
        if (!IsValidHexColor(color))
            throw new InvalidOperationException(
                $"{fieldName} must be a valid hex color in the format '#RRGGBB'.");
    }

    internal static void ValidateString(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"{fieldName} cannot be null, empty, or whitespace.");
    }

    internal static void ValidateList(List<string> list, string fieldName)
    {
        if (list == null || list.Count == 0)
            throw new InvalidOperationException($"{fieldName} cannot be null or empty.");
    }

    internal static void ValidateCollectionNotEmpty<T>(ICollection<T>? collection, string fieldName)
    {
        if (collection == null || collection.Count == 0)
            throw new InvalidOperationException($"{fieldName} cannot be null or empty.");
    }

    internal static void ValidatePattern(string pattern, string intentName)
    {
        try
        {
            _ = new System.Text.RegularExpressions.Regex(pattern);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException(
                $"Intent '{intentName}' contains an invalid regex pattern '{pattern}'. {ex.Message}");
        }
    }

    internal static void ValidateSupportedAction(string action, string intentName)
    {
        if (!SupportedActions.Contains(action))
        {
            throw new InvalidOperationException(
                $"Intent '{intentName}' uses unsupported action '{action}'.");
        }
    }

}
