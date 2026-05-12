using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.SemanticKernel;

using ProductAssistant.Application.Interfaces;
using ProductAssistant.Infrastructure.Repositories;
using ProductAssistant.Infrastructure.Services;
using ProductAssistant.Agents.Agents;
using ProductAssistant.Agents.Plugins;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();


// ========================================
// SERVICES
// ========================================

// repositories
builder.Services.AddSingleton<IDatasheetRepository, DatasheetRepository>();

// state memory
builder.Services.AddSingleton<IConversationStateService, ConversationStateService>();

// cache
builder.Services.AddSingleton<ICacheService, InMemoryCacheService>();

// feedback
builder.Services.AddSingleton<IFeedbackRepository, InMemoryFeedbackRepository>();


// ========================================
// AGENTS
// ========================================

builder.Services.AddSingleton<QaAgent>();
builder.Services.AddSingleton<OrchestratorAgent>();
builder.Services.AddSingleton<FeedbackAgent>();

// ========================================
// SEMANTIC KERNEL
// ========================================

builder.Services.AddSingleton<Kernel>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();

    var kernelBuilder = Kernel.CreateBuilder();

    kernelBuilder.AddAzureOpenAIChatCompletion(
        deploymentName: configuration["AzureOpenAI:Deployment"]!,
        endpoint: configuration["AzureOpenAI:Endpoint"]!,
        apiKey: configuration["AzureOpenAI:ApiKey"]!);

    var kernel = kernelBuilder.Build();


    // ========================================
    // PLUGINS
    // ========================================

    kernel.Plugins.AddFromObject(
        new DatasheetPlugin(
            sp.GetRequiredService<IDatasheetRepository>(),
            sp.GetRequiredService<IConversationStateService>(),
            sp.GetRequiredService<ILogger<DatasheetPlugin>>()));


    kernel.Plugins.AddFromObject(
        new CachePlugin(
            sp.GetRequiredService<ICacheService>()));


    kernel.Plugins.AddFromObject(
        new FeedbackPlugin(
            sp.GetRequiredService<IFeedbackRepository>(),
            sp.GetRequiredService<ILogger<FeedbackPlugin>>()));


    return kernel;
});


// ========================================
// BUILD
// ========================================

var app = builder.Build();

app.Run();