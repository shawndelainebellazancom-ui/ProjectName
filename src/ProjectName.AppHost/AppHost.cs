using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL with pgvector
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithImage("ankane/pgvector", "latest")
    .WithEnvironment("POSTGRES_PASSWORD", "postgres")
    .WithPgAdmin(pgAdmin => pgAdmin
            .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@admin.com")
            .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", "admin"))
    .WithLifetime(ContainerLifetime.Persistent);

var promptDb = postgres.AddDatabase("promptdesigndb");

// Redis
var redis = builder.AddRedis("redis")
    .WithImage("redis:7")
    .WithRedisCommander()
    .WithLifetime(ContainerLifetime.Persistent);

// Ollama
var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithImage("ollama/ollama:latest")
    .WithLifetime(ContainerLifetime.Persistent);

var plannerModel = ollama.AddModel("qwen2.5:32b");

// PromptApi
var promptApi = builder.AddProject<Projects.ProjectName_PromptApi>("promptapi")
    .WithReference(promptDb)
    .WithReference(redis)
    .WithReference(ollama);

// WebApp (Blazor WASM)
var webApp = builder.AddProject<Projects.ProjectName_WebApp>("webapp")
    .WithReference(promptApi)
    .WithExternalHttpEndpoints();

builder.Build().Run();