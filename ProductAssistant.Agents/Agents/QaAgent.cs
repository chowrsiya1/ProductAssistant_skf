using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

using ProductAssistant.Application.Interfaces;
using ProductAssistant.Domain.Entities;

namespace ProductAssistant.Agents.Agents;

public class QaAgent
{
    private readonly Kernel _kernel;
    private readonly IConversationStateService _stateService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<QaAgent> _logger;

    public QaAgent(
        Kernel kernel,
        IConversationStateService stateService,
        IConfiguration configuration,
        ILogger<QaAgent> logger)
    {
        _kernel = kernel;
        _stateService = stateService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> AskAsync(
        string sessionId,
        string message)
    {
        // =========================================
        // GET EXISTING STATE
        // =========================================

        var state = await _stateService.GetAsync(sessionId);

        state ??= new ConversationState
        {
            SessionId = sessionId
        };

        // =========================================
        // EXTRACT DESIGNATION
        // =========================================

        var designation =
            Application.Helpers.ProductDesignationExtractor
                .Extract(message);

        // fallback to memory for follow-up questions
        designation ??= state.LastDesignation;

        _logger.LogInformation(
            "Resolved designation: {Designation}",
            designation);

       
        // LOAD PROMPT FILE 

        var promptPath = _configuration["Prompts:Qa"];

        if (string.IsNullOrWhiteSpace(promptPath))
        {
            _logger.LogError("PROMPTS:QA configuration missing");
        }

        if (!File.Exists(promptPath))
        {
            throw new FileNotFoundException(
                $"Prompt file not found: {promptPath}");
        }

        var prompt = await File.ReadAllTextAsync(promptPath);

        // =========================================
        // KERNEL ARGUMENTS
        // =========================================

        var arguments = new KernelArguments(
            new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            })
        {
            ["sessionId"] = sessionId,
            ["message"] = message,

            ["lastDesignation"] = state.LastDesignation ?? "",

            ["lastAttribute"] = state.LastAttribute ?? "",

            ["lastAnswer"] = state.LastAnswer ?? "",

            ["designation"] = designation ?? ""
        };

        // =========================================
        // EXECUTE PROMPT
        // =========================================

        var result = await _kernel.InvokePromptAsync(
            prompt,
            arguments);

        var answer = result.ToString();

        // =========================================
        // UPDATE MEMORY
        // =========================================

        state.LastDesignation = designation;

        state.LastAnswer = answer;

        await _stateService.SaveAsync(state);

        // =========================================
        // RETURN
        // =========================================

        return answer;
    }
}