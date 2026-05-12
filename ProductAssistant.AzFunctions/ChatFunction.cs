using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using ProductAssistant.Agents.Agents;

namespace ProductAssistant.AzFunctions;

public class ChatFunction
{
    private readonly OrchestratorAgent _orchestrator;
private readonly ILogger<ChatFunction> _logger;
    public ChatFunction(OrchestratorAgent orchestrator, ILogger<ChatFunction> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    [Function("chat")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function,   "post")]
        HttpRequestData req)
    {
        var request = await JsonSerializer.DeserializeAsync<ChatRequest>(req.Body);
        _logger.LogInformation($"Request message {request.Message}");
        //check malcious request
        if (PromptInjectionGuard.IsMalicious(request.Message))
        {
            var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);

            await badResponse.WriteStringAsync(
                "Request blocked due to security policy.");

            return badResponse;
        }
        //call orchaestrator
        var answer = await _orchestrator.HandleAsync(request!.SessionId, request.Message);

        var response = req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            answer
        });

        return response;
    }
}