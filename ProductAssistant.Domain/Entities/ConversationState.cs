namespace ProductAssistant.Domain.Entities;

public class ConversationState
{
    public string SessionId { get; set; } = string.Empty;

    public string? LastDesignation { get; set; }

    public string? LastAttribute { get; set; }

    public string? LastAnswer { get; set; }
}