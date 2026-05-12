using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

public class FeedbackPlugin
{
    private readonly IFeedbackRepository _feedbackRepo;
private readonly ILogger<FeedbackPlugin> _logger;
    public FeedbackPlugin(IFeedbackRepository feedbackRepo, ILogger<FeedbackPlugin> logger)
    {
        _feedbackRepo = feedbackRepo;
        _logger = logger;
    }

    [KernelFunction]
    public async Task<string> SaveFeedback( string sessionId,string message,string? designation = null,
        string? attribute = null, string type = "general")
    {
        var feedback = new FeedbackRecord
        {
            SessionId = sessionId,            
            Designation = designation,            
            Attribute = attribute,
            FeedbackText = message,
            Type = type
        };

        await _feedbackRepo.SaveAsync(feedback);
        _logger.LogInformation("Feedback saved successfully");
        return "Feedback saved successfully";
    }

    [KernelFunction]
    public async Task<string> GetSessionFeedback(string sessionId)
    {
        var data = await _feedbackRepo.GetBySessionAsync(sessionId);

        if (!data.Any())
            return "No feedback found";

        return string.Join("\n",
            data.Select(x =>   $"{x.Designation}-{x.Attribute}: {x.FeedbackText}"));
    }
}