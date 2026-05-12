using Microsoft.AspNetCore.Mvc;
using ProductAssistant.Agents.Agents;
using ProductAssistant.Application.DTOs;

namespace ProductAssistant.API.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly OrchestratorAgent _orchestrator;
    private readonly ILogger<ChatController> _logger;

    public ChatController(OrchestratorAgent orchestrator, ILogger<ChatController> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Post(ChatRequest request)
    {
        if (PromptInjectionGuard.IsMalicious(request.Message))
        {
            return BadRequest("Request blocked due to security policy.");
        }
        var result = await _orchestrator.HandleAsync( request.SessionId,request.Message);
        _logger.LogInformation("you are in Chat Controller");
        return Ok(new ChatResponse
        {
            Answer = result
        });
    }
}