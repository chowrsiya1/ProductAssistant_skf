using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Application.Interfaces;

public interface IFeedbackRepository
{
    Task SaveAsync(FeedbackRecord feedback);
    Task<List<FeedbackRecord>> GetBySessionAsync(string sessionId);
}