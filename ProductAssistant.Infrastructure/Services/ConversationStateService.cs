using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Infrastructure.Services;

public class ConversationStateService : IConversationStateService
{
    private readonly Dictionary<string, ConversationState> _state = new();

    public Task<ConversationState> GetAsync(string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            sessionId = "default";

        if (_state.TryGetValue(sessionId, out var state) && state != null)
        {
            return Task.FromResult(state);
        }

        // ALWAYS CREATE NEW STATE
        state = new ConversationState
        {
            SessionId = sessionId
        };

        _state[sessionId] = state;

        return Task.FromResult(state);
    }
     public Task SaveAsync(ConversationState state)
    {
        if (state == null || string.IsNullOrWhiteSpace(state.SessionId))
            return Task.CompletedTask;

        _state[state.SessionId] = state;

        return Task.CompletedTask;
    }
}