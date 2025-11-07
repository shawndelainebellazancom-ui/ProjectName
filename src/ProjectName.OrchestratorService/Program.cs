using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Repositories;
using ProjectName.Domain.Interfaces;
using ProjectName.Application.Agents;
using ProjectName.Application.Services;
using ProjectName.ServiceDefaults;
using ProjectName.PlannerService;
using ProjectName.MakerService;
using ProjectName.CheckerService;
using ProjectName.ReflectorService;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (logging, health checks, etc.)
builder.AddServiceDefaults();

// Add DbContext and repositories for orchestrator persistence
builder.AddNpgsqlDbContext<AppDbContext>("projectname-db");
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));

// gRPC clients: allow overriding the target via environment variables when running
// outside of Aspire (e.g. local host ports). Environment variable names:
// PLANNER_SERVICE_URL, MAKER_SERVICE_URL, CHECKER_SERVICE_URL, REFLECTOR_SERVICE_URL
string GetServiceUrl(string envName, string defaultUrl, int developmentPort)
{
    var fromCfg = builder.Configuration[envName];
    var fromEnv = Environment.GetEnvironmentVariable(envName);
    var chosen = !string.IsNullOrWhiteSpace(fromEnv) ? fromEnv :
                 (!string.IsNullOrWhiteSpace(fromCfg) ? fromCfg : defaultUrl);

    // When developing locally, fall back to localhost with a deterministic port
    // so DNS names used in container/orchestrator deployments don't break local runs.
    if (builder.Environment.IsDevelopment())
    {
        if (!Uri.TryCreate(chosen, UriKind.Absolute, out var uri) ||
            uri.Host.Contains("projectname-", StringComparison.OrdinalIgnoreCase))
        {
            // preserve scheme if present, otherwise default to https
            var scheme = uri?.Scheme ?? "https";
            chosen = $"{scheme}://localhost:{developmentPort}";
        }
    }

    return chosen;
}

var plannerUrl = GetServiceUrl("PLANNER_SERVICE_URL", "https://projectname-plannerservice", 5101);
var makerUrl = GetServiceUrl("MAKER_SERVICE_URL", "https://projectname-makerservice", 5102);
var checkerUrl = GetServiceUrl("CHECKER_SERVICE_URL", "https://projectname-checkerservice", 5103);
var reflectorUrl = GetServiceUrl("REFLECTOR_SERVICE_URL", "https://projectname-reflectorservice", 5104);

builder.Services.AddGrpcClient<Planner.PlannerClient>(o => o.Address = new Uri(plannerUrl));
builder.Services.AddGrpcClient<Maker.MakerClient>(o => o.Address = new Uri(makerUrl));
builder.Services.AddGrpcClient<Checker.CheckerClient>(o => o.Address = new Uri(checkerUrl));
builder.Services.AddGrpcClient<Reflector.ReflectorClient>(o => o.Address = new Uri(reflectorUrl));

// removed dummy singleton that returned a value type (caused CS0452).
// We'll log the chosen gRPC target URLs after building the app so the logger
// resolves correctly from the built service provider.

builder.Services.AddGrpc();

// Register Semantic Kernel singleton and OrchestratorAgent
builder.Services.AddSingleton<Microsoft.SemanticKernel.Kernel>(sp =>
{
    var kb = Microsoft.SemanticKernel.Kernel.CreateBuilder();
    return kb.Build();
});
builder.Services.AddScoped<ProjectName.Application.Agents.OrchestratorAgent>();

// Register orchestration background loop conditionally.
// Default: enabled in Production, disabled in Development unless RUN_ORCHESTRATION_LOOP=true.
var runOrchestration = builder.Configuration.GetValue("RUN_ORCHESTRATION_LOOP", builder.Environment.IsProduction());
if (runOrchestration)
{
    builder.Services.AddHostedService<OrchestrationLoopService>();
}

var app = builder.Build();

// Log the chosen gRPC service URLs
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Planner service URL: {url}", plannerUrl);
logger.LogInformation("Maker service URL: {url}", makerUrl);
logger.LogInformation("Checker service URL: {url}", checkerUrl);
logger.LogInformation("Reflector service URL: {url}", reflectorUrl);
logger.LogInformation("Orchestration loop enabled: {enabled}", runOrchestration);

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (runOrchestration)
{
    app.MapGrpcService<OrchestratorServiceImpl>();
}

app.MapGet("/", () =>
 "Communication with gRPC endpoints must be made through a gRPC client. " +
 "To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
