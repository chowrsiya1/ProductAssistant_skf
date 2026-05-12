# ProductAssistant – Agentic AI using Semantic Kernel (.NET)

A lightweight Agentic AI system built with **.NET + Microsoft Semantic Kernel** that answers product-related questions from local JSON datasheets using function calling.

---

## 🚀 Features

- Natural language product Q&A (e.g., “What is the width of 6205?”)
- Multi-product JSON datasheet support
- Semantic Kernel function calling (tools/plugins)
- Conversational session memory (state-based)
- Feedback capture agent
- Single HTTP API endpoint (no UI)
- In-memory caching for fast response
- Basic prompt injection protection

---

## 🧱 Architecture

Azure Function HTTP Trigger
        ↓
Orchestrator Agent
        ↓
Q&A / Feedback Agents
        ↓
Semantic Kernel Plugins
        ↓
Datasheet Repository / Cache / Feedback Store

---

## 📁 Project Structure

ProductAssistant
│
├── ProductAssistant.API
│   ├── Controllers/ChatController.cs
│   ├── Program.cs
│
├── ProductAssistant.Application
│   ├── Agents/
│   ├── Interfaces/
│
├── ProductAssistant.Infrastructure
│   ├── Repositories/DatasheetRepository.cs
│   ├── Datasheets/
│       ├── 6205.json
│       ├── 6205 N.json
│
├── ProductAssistant.Domain
│   ├── Entities/
    |
please check folder structure for more overview.

### Prompts 
for agents like FeedbackAgent, OrchestratorAgent and QaAgnet  prompts are in root directory i.e. Prompts and the path configured into local.setting.json 
---

## ⚙️ Prerequisites

- .NET 10 SDK
- Visual Studio / VS Code
- Azure OpenAI resource

---

## 🔐 Configuration

### Option 1: Environment Variables (Recommended)

PowerShell:
step1 : go to terminal and locat the project path 
Root directory : ProductAsistant

step 2: Set Environment Variable
[System.Environment]::SetEnvironmentVariable("AzureOpenAI__Deployment", "pass_your_deployment", "User")
[System.Environment]::SetEnvironmentVariable("AzureOpenAI__ApiKey", "pass_your_key", "User")
[System.Environment]::SetEnvironmentVariable("AzureOpenAI__Endpoint", "pass_your_endurl", "User")

2. you can verify variable setting via below command

echo %AzureOpenAI__ApiKey%

### use command dotnet build to resotre used nuget package , it will restore most of package if  not please follow below steps to restore manually.
step 3 : Install semantic kernel
1.  For OpenAi & Semantic kernel
    dotnet add package Microsoft.AspNetCore.OpenApi  
    dotnet add package Microsoft.SemanticKernel.Connectors.AzureOpenAI  
2.  For Minimal Logging : 
    dotnet add package Microsoft.Extensions.Logging 
3.  For Swagger : 
    dotnet add package Swashbuckle.AspNetCore 

step 4 : go to terminal and build apps using 'dotnet build' command
step 5 : run the program with following below command respectively
    1.cd ProductAssistant.api
    2.'dotnet run'


### Output Screen shot

1. Request input 
![alt text](image.png)
and answer

![alt text](image-1.png)

2. Followup request

![alt text](image-2.png)

3. Feedback 
![alt text](image-3.png)

4. NotFound
![alt text](image-4.png)

5. Request input for data from another json and for athor product

![alt text](image-5.png)

6. A general feedback

![alt text](image-6.png)
