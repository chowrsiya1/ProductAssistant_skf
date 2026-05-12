using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace ProductAssistant.Agents.Agents;

public class FeedbackAgent
{
    private readonly Kernel _kernel;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FeedbackAgent> _logger;

    public FeedbackAgent(
        Kernel kernel,
        IConfiguration configuration,
        ILogger<FeedbackAgent> logger)
    {
        _kernel = kernel;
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

        var promptPath = _configuration["PROMPTS:FEEDBACK"];

        if (string.IsNullOrWhiteSpace(promptPath))
        {
            throw new Exception(
                "PROMPTS:FEEDBACK configuration missing");
        }

        if (!File.Exists(promptPath))
        {
            throw new FileNotFoundException(
                $"Prompt file not found: {promptPath}");
        }

        var prompt = await File.ReadAllTextAsync(promptPath);

        // =========================================
        // PROMPT SETTINGS
        // =========================================

        var arguments = new KernelArguments(
            new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior =  FunctionChoiceBehavior.Auto()
            })
        {
            ["sessionId"] = sessionId,
            ["message"] = message
        };

        // =========================================
        // EXECUTE PROMPT
        // =========================================

        _logger.LogInformation(
            "Executing FeedbackAgent for session: {SessionId}",
            sessionId);

        var result = await _kernel.InvokePromptAsync(
            prompt,
            arguments);

        return result.ToString();
    }
}