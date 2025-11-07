using Microsoft.EntityFrameworkCore;
using ProjectName.Infrastructure.Persistence;
using ProjectName.Domain.Entities;

Console.WriteLine("Seeding Intent and Prompt...");

// Connection string: prefer env var, fallback to localhost mapping used by AppHost
var conn = Environment.GetEnvironmentVariable("ConnectionStrings__projectname-db")
           ?? "Host=localhost;Port=53241;Database=pmcrodb;Username=postgres;Password=postgres123!";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseNpgsql(conn)
    .Options;

using var ctx = new AppDbContext(options);

Console.WriteLine("Ensuring database is available...");
try
{
    ctx.Database.Migrate();
}
catch (Exception ex)
{
    Console.WriteLine($"Database migrate/ensure failed: {ex.Message}");
    // continue; migrations may be already handled by AppHost
}

// Create a minimal Intent
var intent = new Intent
{
    Id = Guid.NewGuid(),
    Goal = "Create a small example output: return a JSON with greeting",
    Scope = "Example",
    Level = "Base",
    Description = "Seeded intent for local testing",
    Tags = new System.Collections.Generic.List<string> { "seed", "example" },
    CreatedAt = DateTime.UtcNow,
    UpdatedAt = DateTime.UtcNow,
    IsActive = true,
    IsDeleted = false,
    DisplayName = "Seed Intent"
};

await ctx.Intents.AddAsync(intent);
await ctx.SaveChangesAsync();
Console.WriteLine($"Inserted Intent: {intent.Id}");

// Create a prompt referencing the planner persona and the new intent
var prompt = new Prompt
{
    Id = Guid.NewGuid(),
    PersonaId = Guid.Parse("11111111-1111-1111-1111-111111111111"), // Planner persona seeded by migrations
    IntentId = intent.Id,
    Version = "1.0.0",
    DisplayName = "Seeded Prompt for testing",
    ExecutionCount = 0,
    CreatedAt = DateTime.UtcNow,
    UpdatedAt = DateTime.UtcNow,
    IsActive = true,
    IsDeleted = false
};

await ctx.Prompts.AddAsync(prompt);
await ctx.SaveChangesAsync();
Console.WriteLine($"Inserted Prompt: {prompt.Id}");

Console.WriteLine("Done.");
