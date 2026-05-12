using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace ProductAssistant.Agents.Agents;

public class FeedbackAgent
{
    private readonly Kernel _kernel;

    public FeedbackAgent(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<string> HandleAsync(
        string sessionId,
        string message)
    {
        var prompt =
        $$"""
        You are a feedback assistant. Detect corrections, feedback, notes.Use plugins to save feedback.
        Confirm politely.
        SessionId: {{sessionId}}
        User Message:
        {{message}}
        """;

        var settings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
            };

        var result = await _kernel.InvokePromptAsync(
            prompt,
            new(settings));

        return result.ToString();
    }
}