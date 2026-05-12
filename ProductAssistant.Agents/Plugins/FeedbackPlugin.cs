using Microsoft.SemanticKernel;
using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Agents.Plugins;

public class FeedbackPlugin
{
    private readonly IFeedbackRepository _repository;

    public FeedbackPlugin(
        IFeedbackRepository repository)
    {
        _repository = repository;
    }

    [KernelFunction]
    public async Task SaveFeedback(string sessionId, string product, string attribute,string feedback)
    {
        await _repository.SaveAsync(new FeedbackRecord
        {
            SessionId = sessionId,
            ProductDesignation = product,
            Attribute = attribute,
            FeedbackText = feedback,
            CreatedAt = DateTime.UtcNow
        });
    }
}