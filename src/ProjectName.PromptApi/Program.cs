// src/ProjectName.PromptApi/Program.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Data;
using ProjectName.Infrastructure.Repositories;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// === Add Aspire Service Defaults ===
builder.AddServiceDefaults();

// === Configure PostgreSQL with Aspire ===
builder.AddNpgsqlDbContext<AppDbContext>("promptdesigndb");

// === Configure Redis with Aspire ===
builder.AddRedisClient("redis");

// === Register Repositories & Unit of Work ===
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// === Add Controllers ===
builder.Services.AddControllers();

// === Add OpenAPI/Swagger ===
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ProjectName Prompt Design API",
        Version = "v1",
        Description = "PMCR-O Self-Referential CRUD API for Cognitive Prompts"
    });
});

// === Add CORS ===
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

// === Configure Middleware ===
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProjectName API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at app's root   

    });

    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    try
    {
        logger.LogInformation("Applying migrations to promptdb...");
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("Migrations applied successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to apply migrations.");
        throw;
    }


}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapDefaultEndpoints();

app.Run();