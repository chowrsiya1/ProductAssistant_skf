using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using ProductAssistant.Application.Interfaces;

namespace ProductAssistant.Agents.Plugins;

public class DatasheetPlugin
{
    private readonly IDatasheetRepository _repository;
    private readonly ILogger<DatasheetPlugin> _logger;
    private readonly IConversationStateService _stateService;
    public DatasheetPlugin( IDatasheetRepository repository,IConversationStateService stateService, ILogger<DatasheetPlugin> logger )
    {
        _repository = repository;
        _logger = logger;
        _stateService = stateService;
    }

   [KernelFunction]
    public async Task<string> GetProductData(string sessionId, string designation)
    {
        _logger.LogInformation(
            "PLUGIN CALLED -> sessionId: {SessionId}, designation: {Designation}",
            sessionId,
            designation);

        if (string.IsNullOrWhiteSpace(designation))
            return "NOT_FOUND";

        var result = await _repository.GetProductJsonAsync(designation);

        if (string.IsNullOrWhiteSpace(result))
        {
            _logger.LogWarning("No product found for: {Designation}", designation);
            return "NOT_FOUND";
        }


        // Get state
        var state = await _stateService.GetAsync(sessionId);
                    

        // Update state
        state.LastDesignation = designation;
        state.LastAnswer = result;

        await _stateService.SaveAsync(state);

        _logger.LogInformation(
            "State updated for session: {SessionId}",
            sessionId);

        //return ONLY JSON to LLM
        return result;
    }
}