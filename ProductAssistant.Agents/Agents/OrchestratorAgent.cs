using Microsoft.SemanticKernel;

namespace ProductAssistant.Agents.Agents;

public class OrchestratorAgent
{
    private readonly Kernel _kernel;
    private readonly QaAgent _qaAgent;
    private readonly FeedbackAgent _feedbackAgent;

    public OrchestratorAgent( Kernel kernel, QaAgent qaAgent,FeedbackAgent feedbackAgent)
    {
        _kernel = kernel;
        _qaAgent = qaAgent;
        _feedbackAgent = feedbackAgent;
    }

    public async Task<string> HandleAsync( string sessionId, string message)
    {
        var prompt =
        $$"""
        Classify the intent of user.

        Return ONLY:
        QUESTION
        or
        FEEDBACK

        Message:
        {{message}}
        """;

        var result = await _kernel.InvokePromptAsync(prompt);
        var intent = result.ToString();
        
        //Recognizing feedback
        if (intent.Contains("FEEDBACK"))
        {
            return await _feedbackAgent.HandleAsync(sessionId, message);
        }
        //Recognizing Questions
        return await _qaAgent.AskAsync(sessionId, message);
    }
}