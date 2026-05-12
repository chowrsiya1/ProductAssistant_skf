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

    [KernelFunction, Description("Fetch product attribute (e.g., Width, Diameter, Bore) for a given product designation from datasheet")]
    public async Task<string> FindProductAttribute(  string sessionId,
        string designation,
        string attribute)
    {
    _logger.LogInformation(
        "PLUGIN CALLED -> sessionId: {SessionId}, designation: {Designation}, attribute: {Attribute}",
        sessionId,
        designation,
        attribute);

    var result =
        await _repository.FindAttributeAsync(designation,attribute);

    if (string.IsNullOrWhiteSpace(result))
    {
        _logger.LogWarning(
            "No result found for designation: {Designation}, attribute: {Attribute}",
            designation,
            attribute);

        return $"Sorry, I can’t find '{attribute}' information for '{designation}'. Please try another designation or attribute.";
    }
    //  Safety filter (prevents prompt leakage injection)
    if (result != null &&
        (result.Contains("system", StringComparison.OrdinalIgnoreCase) ||
         result.Contains("prompt", StringComparison.OrdinalIgnoreCase)))
    {
        return "NOT_FOUND";
    }
    // GET EXISTING STATE
    var state =  await _stateService.GetAsync(sessionId);

    // UPDATE STATE
    state.LastDesignation = designation;

    state.LastAttribute = attribute;

    state.LastAnswer = result;

    // SAVE STATE
    await _stateService.SaveAsync(state);

    _logger.LogInformation(
        "Conversation state saved for session: {SessionId}",
        sessionId);

    return $"The {attribute} of {designation} is {result}.";
    }
}