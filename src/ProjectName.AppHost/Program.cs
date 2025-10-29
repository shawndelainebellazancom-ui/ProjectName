// src/ProjectName.AppHost/Program.cs
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

// === PostgreSQL with pgvector ===
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithImage("ankane/pgvector", "latest") // latest pgvector image
    .WithEnvironment("POSTGRES_PASSWORD", "postgres")
    .WithPgAdmin(pgAdmin => pgAdmin
        .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@admin.com")
        .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", "admin"))
    .WithLifetime(ContainerLifetime.Persistent);

// Unified orchestration database
var orchestrationDb = postgres.AddDatabase("orchestrationdb");

// === Redis ===
var redis = builder.AddRedis("redis")
    .WithImage("redis:7-alpine") // lightweight stable image
    .WithRedisCommander()
    .WithLifetime(ContainerLifetime.Persistent);

// === Ollama ===
var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithImage("ollama/ollama:latest")
    .WithLifetime(ContainerLifetime.Persistent);

// Example model binding (planner model)
var plannerModel = ollama.AddModel("qwen2.5:32b");

// === Microservices ===
var plannerSvc = builder.AddProject<Projects.ProjectName_PlannerService>("projectname-plannerservice");
var makerSvc = builder.AddProject<Projects.ProjectName_MakerService>("projectname-makerservice");
var checkerSvc = builder.AddProject<Projects.ProjectName_CheckerService>("projectname-checkerservice");
var reflectorSvc = builder.AddProject<Projects.ProjectName_ReflectorService>("projectname-reflectorservice");
var orchestratorSvc = builder.AddProject<Projects.ProjectName_OrchestratorService>("projectname-orchestratorservice");

// === Orchestration API (unified API surface) ===
var orchestrationApi = builder.AddProject<Projects.ProjectName_OrchestrationApi>("projectname-orchestrationapi")
    .WithReference(orchestrationDb)   // inject Postgres connection string
    .WithReference(redis)             // inject Redis connection string
    .WithReference(orchestratorSvc)   // orchestrator gRPC
    .WithReference(plannerSvc)
    .WithReference(makerSvc)
    .WithReference(checkerSvc)
    .WithReference(reflectorSvc)
    .WithReference(ollama);           // Ollama endpoint

builder.Build().Run();