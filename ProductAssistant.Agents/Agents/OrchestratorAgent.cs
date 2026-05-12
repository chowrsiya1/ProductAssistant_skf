using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace ProductAssistant.Agents.Agents;

public class OrchestratorAgent
{
    private readonly Kernel _kernel;
    private readonly QaAgent _qaAgent;
    private readonly FeedbackAgent _feedbackAgent;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrchestratorAgent> _logger;

    public OrchestratorAgent(
        Kernel kernel,
        QaAgent qaAgent,
        FeedbackAgent feedbackAgent,
        IConfiguration configuration,
        ILogger<OrchestratorAgent> logger)
    {
        _kernel = kernel;
        _qaAgent = qaAgent;
        _feedbackAgent = feedbackAgent;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> HandleAsync(
        string sessionId,
        string message)
    {
        // =========================================
        // LOAD PROMPT FILE
        // =========================================

        var promptPath =
            _configuration["PROMPTS:ORCHESTRATOR"];

        if (string.IsNullOrWhiteSpace(promptPath))
        {
            throw new Exception(
                "PROMPTS:ORCHESTRATOR configuration missing");
        }

        if (!File.Exists(promptPath))
        {
            throw new FileNotFoundException(
                $"Prompt file not found: {promptPath}");
        }

        var prompt =
            await File.ReadAllTextAsync(promptPath);

        // =========================================
        // EXECUTION SETTINGS
        // =========================================

        var arguments = new KernelArguments(
            new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.None()
            })
        {
            ["sessionId"] = sessionId,
            ["message"] = message
        };

        // =========================================
        // CLASSIFY INTENT
        // =========================================

        _logger.LogInformation(
            "Classifying intent for session: {SessionId}",
            sessionId);

        var result = await _kernel.InvokePromptAsync(
            prompt,
            arguments);

        var intent = result.ToString()
            .Trim()
            .ToUpperInvariant();

        _logger.LogInformation(
            "Detected intent: {Intent}",
            intent);

        // =========================================
        // ROUTE TO FEEDBACK AGENT
        // =========================================

        if (intent.Contains("FEEDBACK"))
        {
            return await _feedbackAgent.HandleAsync(
                sessionId,
                message);
        }

        // =========================================
        // DEFAULT ROUTE TO QA AGENT
        // =========================================

        return await _qaAgent.AskAsync(
            sessionId,
            message);
    }
}