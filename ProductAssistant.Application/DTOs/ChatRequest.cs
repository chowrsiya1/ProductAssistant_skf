namespace ProductAssistant.Application.DTOs;

public class ChatRequest
{
    public string SessionId { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}