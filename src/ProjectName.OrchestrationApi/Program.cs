using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Npgsql;
using ProjectName.Application;
using ProjectName.Application.Services;
using ProjectName.CheckerService;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Repositories;
using ProjectName.MakerService;
using ProjectName.OrchestratorService;
using ProjectName.PlannerService;
using ProjectName.ReflectorService;
using ProjectName.ServiceDefaults;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using ModelContextProtocol;
using Microsoft.Agents.AI;
using ProjectName.Application.AI;
using ProjectName.Application.AI.Tooling;
using System.Text.Json;
using CommunityToolkit.Aspire.OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// === AutoMapper ===
builder.Services.AddAutoMapper(typeof(AssemblyMarker).Assembly);

// === Aspire Service Defaults ===
builder.AddServiceDefaults();

// === PostgreSQL ===
builder.AddNpgsqlDbContext<AppDbContext>("projectname-db");

// === Redis ===
builder.AddRedisClient("redis");

// === Ollama AI Client (local models) ===
// Register Ollama API client via Aspire/CommunityToolkit extension which provides IChatClient
builder.AddOllamaApiClient("ollama");

// === Repositories & Unit of Work ===
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));

// === Tooling registrations ===
builder.Services.AddScoped<PromptCompiler>();
builder.Services.AddScoped<CompilePromptTool>();
builder.Services.AddScoped<SaveThoughtTool>();
builder.Services.AddScoped<FunctionRouter>();

// === Agent factory (application adapter) ===
// Make scoped so it can consume scoped IAiRunner
builder.Services.AddScoped<AgentFactory>();

// Register AiRunner HttpClient as fallback
builder.Services.AddHttpClient<AiRunner>();
builder.Services.AddScoped<AiRunner>();

// Register IAiRunner conditionally: use OllamaAiRunner when IChatClient is registered, otherwise use AiRunner
builder.Services.AddScoped<IAiRunner>(sp =>
{
 var chatClient = sp.GetService<IChatClient>();
 if (chatClient != null)
 {
 var logger = sp.GetRequiredService<ILogger<OllamaAiRunner>>();
 return new OllamaAiRunner(chatClient, logger);
 }
 // fallback to simple HTTP runner
 return sp.GetRequiredService<AiRunner>();
});

// === gRPC Clients (support env var overrides) ===
string GetServiceUrl(string envName, string defaultUrl)
{
    var fromCfg = builder.Configuration[envName];
    var fromEnv = Environment.GetEnvironmentVariable(envName);
    var chosen = !string.IsNullOrWhiteSpace(fromEnv) ? fromEnv : (!string.IsNullOrWhiteSpace(fromCfg) ? fromCfg : defaultUrl);
    return chosen;
}

var orchestratorUrl = GetServiceUrl("ORCHESTRATOR_SERVICE_URL", "http://projectname-orchestratorservice");
var plannerUrl = GetServiceUrl("PLANNER_SERVICE_URL", "http://projectname-plannerservice");
var makerUrl = GetServiceUrl("MAKER_SERVICE_URL", "http://projectname-makerservice");
var checkerUrl = GetServiceUrl("CHECKER_SERVICE_URL", "http://projectname-checkerservice");
var reflectorUrl = GetServiceUrl("REFLECTOR_SERVICE_URL", "http://projectname-reflectorservice");

builder.Services.AddGrpcClient<Orchestrator.OrchestratorClient>(o => o.Address = new Uri(orchestratorUrl));
builder.Services.AddGrpcClient<Planner.PlannerClient>(o => o.Address = new Uri(plannerUrl));
builder.Services.AddGrpcClient<Maker.MakerClient>(o => o.Address = new Uri(makerUrl));
builder.Services.AddGrpcClient<Checker.CheckerClient>(o => o.Address = new Uri(checkerUrl));
builder.Services.AddGrpcClient<Reflector.ReflectorClient>(o => o.Address = new Uri(reflectorUrl));

// === AGENTS (Pattern A registration) ===
// Use AgentFactory fallback when IChatClient isn't available to avoid DI failures at startup
builder.Services.AddAIAgent("PlannerAgent", (sp, key) =>
{
 var chatClient = sp.GetService<IChatClient>();
 if (chatClient != null)
 {
 return new ChatClientAgent(chatClient, name: key, instructions: """
 You are the Planner in a PMCR-O cognitive loop.
 Break down intents into tasks, return JSON plan.
 Use the FunctionRouter via an HTTP/Side channel provided by the hosting application when needed.
 """);
 }
 var factory = sp.GetRequiredService<AgentFactory>();
			return null!;
});

builder.Services.AddAIAgent("MakerAgent", (sp, key) =>
{
 var chatClient = sp.GetService<IChatClient>();
 if (chatClient != null)
 {
 return new ChatClientAgent(chatClient, name: key, instructions: """
 You are the Maker in a PMCR-O cognitive loop.
 Generate code, configs, and tests.
 """);
 }
 var factory = sp.GetRequiredService<AgentFactory>();
			return null!;
});

builder.Services.AddAIAgent("CheckerAgent", (sp, key) =>
{
 var chatClient = sp.GetService<IChatClient>();
 if (chatClient != null)
 {
 return new ChatClientAgent(chatClient, name: key, instructions: """
 You are the Checker in a PMCR-O cognitive loop.
 Validate artifacts and report results.
 """);
 }
 var factory = sp.GetRequiredService<AgentFactory>();
			return null!;
});

builder.Services.AddAIAgent("ReflectorAgent", (sp, key) =>
{
 var chatClient = sp.GetService<IChatClient>();
 if (chatClient != null)
 {
 return new ChatClientAgent(chatClient, name: key, instructions: """
 You are the Reflector in a PMCR-O cognitive loop.
 Analyze outcomes and create new recovery intents.
 """);
 }
 var factory = sp.GetRequiredService<AgentFactory>();
			return null!;
});

// === Controllers & Swagger ===
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
 c.SwaggerDoc("v1", new OpenApiInfo
 {
 Title = "ProjectName Orchestration API",
 Version = "v1",
 Description = "Unified API for PMCR-O orchestration and prompt management"
 });
});

// === CORS ===
builder.Services.AddCors(options =>
{
 options.AddPolicy("AllowAll", policy =>
 {
 policy.AllowAnyOrigin()
 .AllowAnyMethod()
 .AllowAnyHeader();
 });
});

var app = builder.Build();

// Add MCP server services (ModelContextProtocol.AspNetCore) and map tools later
try
{
    builder.Services.AddMcpServer();
}
catch
{
    // If the extension method is not available at compile-time, the package may be missing.
}

// Log gRPC target addresses
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation(
        "gRPC client targets: Orchestrator={Orchestrator}, Planner={Planner}, Maker={Maker}, Checker={Checker}, Reflector={Reflector}",
        orchestratorUrl, plannerUrl, makerUrl, checkerUrl, reflectorUrl);
}

// === Apply EF Core Migrations Automatically ===
using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 var logger = services.GetRequiredService<ILogger<Program>>();

 try
 {
 var context = services.GetRequiredService<AppDbContext>();
 var canConnect = await context.Database.CanConnectAsync();

 if (!canConnect)
 {
 logger.LogInformation("Database does not exist. Creating and applying migrations...");
 await context.Database.MigrateAsync();
 }
 else
 {
 var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
 if (pendingMigrations.Any())
 {
 logger.LogInformation("Applying {Count} pending migrations", pendingMigrations.Count());
 await context.Database.MigrateAsync();
 }
 else
 {
 logger.LogInformation("Database is up to date. No migrations to apply.");
 }
 }
 logger.LogInformation("Database migration check completed successfully");
 }
 catch (Npgsql.PostgresException ex) when (ex.SqlState == "42P07")
 {
 logger.LogWarning("Some database objects already exist. Continuing...");
 }
 catch (Exception ex)
 {
 logger.LogError(ex, "An error occurred while migrating the database");
 if (app.Environment.IsDevelopment())
 {
 logger.LogWarning("Continuing despite migration error in development mode");
 }
 else
 {
 throw;
 }
 }
}

// === Middleware ===
if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI(c =>
 {
 c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProjectName Orchestration API v1");
 c.RoutePrefix = string.Empty;
 });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapDefaultEndpoints();

// Map MCP agent tool(s) if available
try
{
    app.MapMcpAgentTool();
}
catch
{
    // No-op if MCP mapping not available at runtime
}

await app.RunAsync();
