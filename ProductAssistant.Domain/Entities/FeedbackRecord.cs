namespace ProductAssistant.Domain.Entities;

public class FeedbackRecord
{
    public string SessionId { get; set; } = string.Empty;

    public string ProductDesignation { get; set; } = string.Empty;

    public string Attribute { get; set; } = string.Empty;

    public string FeedbackText { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}