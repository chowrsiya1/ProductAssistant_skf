using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Infrastructure.Services;

public class InMemoryFeedbackRepository : IFeedbackRepository
{
    private readonly List<FeedbackRecord> _records = [];

    public Task SaveAsync(FeedbackRecord feedback)
    {
        _records.Add(feedback);

        return Task.CompletedTask;
    }

    Task<List<FeedbackRecord>> IFeedbackRepository.GetBySessionAsync(string sessionId)
    {
        var result = _records
            .Where(x => x.SessionId == sessionId)
            .ToList();

        return Task.FromResult(result);
    }

}