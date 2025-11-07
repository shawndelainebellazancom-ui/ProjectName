using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("pmcro-password", secret: true);

var postgres = builder.AddPostgres("pmcro", password: postgresPassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin()
    .WithDataVolume();

var db = postgres.AddDatabase("projectname-db");
// NOTE: Aspire maps container ports to dynamic host ports by default. For local dev
// it's convenient to have a stable host port for Postgres (so services can use
// a fixed connection string). Some Aspire versions expose an API to request
// a published/host port on the container (for example: `.WithHostPort(5432)` or
// `.WithPortMapping(hostPort: 5432, containerPort: 5432)`). If your Aspire
// package exposes that, you can add it above when creating `postgres`.
//
// This repository includes `scripts/set-db-port.ps1` which detects the Docker
// host port mapped to container 5432/tcp and either sets the env var
// `ConnectionStrings__projectname-db` for a process or patches
// `src/ProjectName.OrchestratorService/appsettings.Development.json`.
// Use the helper when running services locally if Aspire is leaving ports
// dynamic:
//   .\scripts\set-db-port.ps1 -PatchFile
//   dotnet run --project src/ProjectName.AppHost/ProjectName.AppHost.csproj


// === Redis ===
var redis = builder.AddRedis("redis")
    .WithImage("redis:7-alpine")
    .WithRedisCommander()
    .WithLifetime(ContainerLifetime.Persistent);

// === Ollama ===
var ollama = builder.AddOllama("ollama")
    .WithDataVolume()
    .WithImage("ollama/ollama:latest")
    .WithLifetime(ContainerLifetime.Persistent);

// Example model binding
var plannerModel = ollama.AddModel("qwen2.5:32b");

// === Microservices ===
var plannerSvc = builder.AddProject<Projects.ProjectName_PlannerService>("projectname-plannerservice");
var makerSvc = builder.AddProject<Projects.ProjectName_MakerService>("projectname-makerservice");
var checkerSvc = builder.AddProject<Projects.ProjectName_CheckerService>("projectname-checkerservice");
var reflectorSvc = builder.AddProject<Projects.ProjectName_ReflectorService>("projectname-reflectorservice");
var orchestratorSvc = builder.AddProject<Projects.ProjectName_OrchestratorService>("projectname-orchestratorservice");

// === Orchestration API ===
var orchestrationApi = builder.AddProject<Projects.ProjectName_OrchestrationApi>("projectname-orchestrationapi")
    .WithReference(db)
    .WithReference(redis)
    .WithReference(orchestratorSvc)
    .WithReference(plannerSvc)
    .WithReference(makerSvc)
    .WithReference(checkerSvc)
    .WithReference(reflectorSvc)
    .WithReference(ollama);

builder.Build().Run();
