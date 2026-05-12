using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Application.Interfaces;

public interface IConversationStateService
{
    Task<ConversationState?> GetAsync(string sessionId);

    Task SaveAsync(ConversationState state);
}