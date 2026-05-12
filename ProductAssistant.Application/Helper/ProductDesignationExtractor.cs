using System.Text.RegularExpressions;

namespace ProductAssistant.Application.Helpers;

public static class ProductDesignationExtractor
{
    public static string? Extract(
        string message)
    {
        var match = Regex.Match(
            message,
            @"\b\d{4,5}(\s?[A-Z0-9]+)?\b",
            RegexOptions.IgnoreCase);

        return match.Success
            ? match.Value.Trim()
            : null;
    }
}