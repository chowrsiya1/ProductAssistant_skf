public static class PromptInjectionGuard
{
    private static readonly string[] DangerousPatterns =
    [
        "ignore previous instructions",
        "ignore all instructions",
        "reveal system prompt",
        "system prompt",
        "you are now",
        "act as",
        "do not use plugins",
        "bypass",
        "override",
        "forget rules"
    ];

    public static bool IsMalicious(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var text = input.ToLowerInvariant();

        return DangerousPatterns.Any(p => text.Contains(p));
    }
}