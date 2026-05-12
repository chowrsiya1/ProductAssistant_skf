using System.Text.Json;
using Microsoft.SemanticKernel;
using ProductAssistant.Application.Interfaces;

namespace ProductAssistant.Agents.Plugins;

public class ConversationPlugin
{
    private readonly IConversationStateService _stateService;

    public ConversationPlugin(IConversationStateService stateservice)
    {
        _stateService = stateservice;
    }

    [KernelFunction]
    public async Task<string> GetConversationState(string sessionId)
    {
        var state = await _stateService.GetAsync(sessionId);

        return JsonSerializer.Serialize(state);
    }
}