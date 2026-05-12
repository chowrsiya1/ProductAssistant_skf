using Microsoft.SemanticKernel;
using ProductAssistant.Agents.Agents;
using ProductAssistant.Agents.Plugins;
using ProductAssistant.Application.Interfaces;
using ProductAssistant.Infrastructure.Repositories;
using ProductAssistant.Infrastructure.Services;


var builder = WebApplication.CreateBuilder(args);

//Built in loggig
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDatasheetRepository,DatasheetRepository>();

builder.Services.AddSingleton<ICacheService,InMemoryCacheService>();

builder.Services.AddSingleton<IConversationStateService,ConversationStateService>();

builder.Services.AddSingleton<IFeedbackRepository,InMemoryFeedbackRepository>();
//reading configuration

var config = builder.Configuration;
var apiKey = config["AzureOpenAI:ApiKey"];
var endpoint = config["AzureOpenAI:Endpoint"];
var deployment = config["AzureOpenAI:Deployment"];

builder.Services.AddSingleton(sp =>
{
    // Create logger
    var loggerFactory =  sp.GetRequiredService<ILoggerFactory>();

    var logger = loggerFactory.CreateLogger("KernelLogger");
    logger.LogInformation("Initializing Semantic Kernel...");
    
    var kernelBuilder = Kernel.CreateBuilder();

    kernelBuilder.AddAzureOpenAIChatCompletion(
        deploymentName: deployment,
        endpoint: endpoint,
        apiKey: apiKey
         );

    var kernel = kernelBuilder.Build();
 logger.LogInformation("Registering Semantic Kernel plugins...");

    kernel.Plugins.AddFromObject(
    new DatasheetPlugin(
        sp.GetRequiredService<IDatasheetRepository>(),
        sp.GetRequiredService<IConversationStateService>(),
        sp.GetRequiredService<ILogger<DatasheetPlugin>>())
        );

    kernel.Plugins.AddFromObject(
        new ConversationPlugin(
            sp.GetRequiredService<IConversationStateService>()));

    kernel.Plugins.AddFromObject(
        new FeedbackPlugin(
            sp.GetRequiredService<IFeedbackRepository>()));

   
    return kernel;
});

builder.Services.AddSingleton<QaAgent>();
builder.Services.AddSingleton<FeedbackAgent>();
builder.Services.AddSingleton<OrchestratorAgent>();

var app = builder.Build();

var logger =  app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Appliaction has been started!!!");
app.UseSwagger();

app.UseSwaggerUI();
app.MapControllers();
app.Run();