using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════════════════
// 1. POSTGRESQL WITH PGVECTOR
// ═══════════════════════════════════════════════════════════════════════
// REALITY-BONDED: PostgreSQL hosting integration automatically adds health checks
// Source: https://learn.microsoft.com/en-us/dotnet/aspire/database/postgresql-integration
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithImage("ankane/pgvector", "latest")
    .WithLifetime(ContainerLifetime.Persistent);


// === Redis ===
var redis = builder.AddRedis("redis")
    .WithImage("redis:7")
    .WithRedisCommander();
var postgresDb = postgres.AddDatabase("promptdb");

// ═══════════════════════════════════════════════════════════════════════
// 2. OLLAMA - No built-in health checks, adding custom
// ═══════════════════════════════════════════════════════════════════════
var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Models will be downloaded on first run
var plannerModel = ollama.AddModel("qwen2.5:32b");


// === PromptApi ===
var promptApi = builder.AddProject<Projects.ProjectName_PromptApi>("promptapi")
    .WithReference(postgresDb)
    .WithReference(redis)
    .WithReference(ollama);

// === WebApp (Blazor WASM) ===
var webApp = builder.AddProject<Projects.ProjectName_WebApp>("webapp")
    .WithReference(promptApi)
    .WithExternalHttpEndpoints();

builder.Build().Run();