using Microsoft.EntityFrameworkCore;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Repositories;
using ProjectName.Application.Agents;
using ProjectName.Application.AI;
using ProjectName.PlannerService.Services;
using ProjectName.ServiceDefaults;
using ProjectName.Domain.Interfaces;
using ProjectName.Application.Services;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Aspire defaults
builder.AddServiceDefaults();

// Postgres DbContext
builder.AddNpgsqlDbContext<AppDbContext>("projectname-db");

// Redis cache (optional) - provide in-memory fallback for development
builder.AddRedisClient("redis");
builder.Services.AddDistributedMemoryCache();

// gRPC
builder.Services.AddGrpc();

// Register domain/application dependencies
// Register repositories & Unit of Work
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericService<>), typeof(ProjectName.Application.Services.GenericService<>));

// Register PromptCompiler and AgentFactory
builder.Services.AddScoped<PromptCompiler>();
builder.Services.AddScoped<ProjectName.Application.AI.AgentFactory>();

// Register IAiRunner with HttpClient support
builder.Services.AddHttpClient<AiRunner>();
builder.Services.AddScoped<IAiRunner, AiRunner>();

// Register Semantic Kernel (shared Kernel instance)
builder.Services.AddSingleton<Kernel>(sp =>
{
	var config = builder.Configuration;
	var kb = Kernel.CreateBuilder();

	// If an Ollama endpoint is configured, register Ollama generation
	// Optionally configure external LLMs here if available (Ollama/OpenAI). Kept empty for build-time safety.

	return kb.Build();
});

// Register PlannerAgent
builder.Services.AddScoped<PlannerAgent>();

var app = builder.Build();

// Map gRPC service
app.MapGrpcService<PlannerServiceImpl>();

// Map health endpoints
app.MapDefaultEndpoints();

app.Run();
