namespace ProductAssistant.Domain.Entities;

public class FeedbackRecord
{
    public string SessionId { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string Attribute { get; set; } = string.Empty;

    public string FeedbackText { get; set; } = string.Empty;
    public string Type { get; set; } = "general";  // helpful / correction / issue
    public DateTime CreatedAt { get; set; }
}