using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using ProjectName.Application;
using ProjectName.Application.Services;
using ProjectName.CheckerService;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Persistence.ProjectName.Infrastructure.Persistence;
using ProjectName.Infrastructure.Repositories;
using ProjectName.MakerService;
using ProjectName.OrchestratorService;
using ProjectName.PlannerService;
using ProjectName.ReflectorService;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// === AutoMapper ===
builder.Services.AddAutoMapper(typeof(AssemblyMarker).Assembly);

// === Aspire Service Defaults ===
builder.AddServiceDefaults();

// === PostgreSQL ===
builder.AddNpgsqlDbContext<AppDbContext>("orchestrationdb");

// === Redis ===
builder.AddRedisClient("redis");

// === Repositories & Unit of Work ===
// In Program.cs or Startup.cs
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));



// === gRPC Clients ===
// Adjust names to match your generated clients
builder.Services.AddGrpcClient<Orchestrator.OrchestratorClient>("orchestrator");
builder.Services.AddGrpcClient<Planner.PlannerClient>("planner");
builder.Services.AddGrpcClient<Maker.MakerClient>("maker");
builder.Services.AddGrpcClient<Checker.CheckerClient>("checker");
builder.Services.AddGrpcClient<Reflector.ReflectorClient>("reflector");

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

// === Apply EF Core Migrations Automatically ===
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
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

await app.RunAsync();