// ============================================================================
// ORCHESTRATOR SERVICE - Program.cs
// ============================================================================

using Microsoft.EntityFrameworkCore;
using ProjectName.Application.Agents;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Repositories;
using ProjectName.OrchestratorService.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// ADD SERVICE DEFAULTS (OpenTelemetry, Health Checks, etc.)
// ============================================================================

builder.AddServiceDefaults();

// ============================================================================
// DATABASE CONFIGURATION
// ============================================================================

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["POSTGRES_CONNECTION"];

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorCodesToAdd: null);
    }));

// ============================================================================
// REPOSITORY & UNIT OF WORK
// ============================================================================

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ============================================================================
// AGENT REGISTRATION
// ============================================================================

builder.Services.AddScoped<PlannerAgent>();
builder.Services.AddScoped<MakerAgent>();
builder.Services.AddScoped<CheckerAgent>();
builder.Services.AddScoped<ReflectorAgent>();
builder.Services.AddScoped<OptimizerAgent>();
builder.Services.AddScoped<OrchestratorAgent>();

// ============================================================================
// GRPC SERVICES
// ============================================================================

builder.Services.AddGrpc(options =>
{
    options.MaxReceiveMessageSize = 16 * 1024 * 1024; // 16 MB
    options.MaxSendMessageSize = 16 * 1024 * 1024;
});

builder.Services.AddGrpcReflection();

// ============================================================================
// BUILD APP
// ============================================================================

var app = builder.Build();

// ============================================================================
// CONFIGURE MIDDLEWARE
// ============================================================================

app.MapDefaultEndpoints();

app.MapGrpcService<OrchestratorServiceImpl>();
app.MapGrpcReflectionService();

app.MapGet("/", () => "Orchestrator Service is running. Use gRPC client to communicate.");

// ============================================================================
// RUN APP
// ============================================================================

app.Run();
