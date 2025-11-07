// src/ProjectName.Infrastructure/Persistence/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence.Configurations;
using System.Text.Json; // Fix typo: Configurationsp → Configurations

namespace ProjectName.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Persona> Personas { get; set; } = null!;
        public DbSet<Intent> Intents { get; set; } = null!;
        public DbSet<Context> Contexts { get; set; } = null!;
        public DbSet<Format> Formats { get; set; } = null!;
        public DbSet<Constraint> Constraints { get; set; } = null!;
        public DbSet<Thought> Thoughts { get; set; } = null!;
        public DbSet<Prompt> Prompts { get; set; } = null!;
        public DbSet<Cycle> Cycles { get; set; } = null!;
        public DbSet<Plugin> Plugins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurations
            modelBuilder.ApplyConfiguration(new PersonaConfiguration());
            modelBuilder.ApplyConfiguration(new IntentConfiguration());
            modelBuilder.ApplyConfiguration(new ContextConfiguration());
            modelBuilder.ApplyConfiguration(new FormatConfiguration());
            modelBuilder.ApplyConfiguration(new ConstraintConfiguration());
            modelBuilder.ApplyConfiguration(new ThoughtConfiguration());
            modelBuilder.ApplyConfiguration(new PromptConfiguration());
            modelBuilder.ApplyConfiguration(new CycleConfiguration());
            modelBuilder.ApplyConfiguration(new PluginConfiguration());

            // Global soft-delete filters
            modelBuilder.Entity<Persona>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Intent>().HasQueryFilter(i => !i.IsDeleted);
            modelBuilder.Entity<Context>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Format>().HasQueryFilter(f => !f.IsDeleted);
            modelBuilder.Entity<Constraint>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Thought>().HasQueryFilter(t => !t.IsDeleted);
            modelBuilder.Entity<Prompt>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Cycle>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Plugin>().HasQueryFilter(p => !p.IsDeleted);

            // Deterministic seed data
            SeedInitialData(modelBuilder);
        }

        private void SeedInitialData(ModelBuilder modelBuilder)
        {
            var staticTimestamp = new DateTime(2025, 11, 6, 0, 0, 0, DateTimeKind.Utc); // FIXED STATIC DATE

            var plannerPersonaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var makerPersonaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var checkerPersonaId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var reflectorPersonaId = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var optimizerPersonaId = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var orchestratorPersonaId = Guid.Parse("66666666-6666-6666-6666-666666666666");

            modelBuilder.Entity<Persona>().HasData(
                new Persona
                {
                    Id = plannerPersonaId,
                    Role = "Planner",
                    Name = "Strategic Planner",
                    Voice = "Analytical and structured",
                    MetaLevel = "Base",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "goal decomposition", "risk analysis", "resource planning" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Plan" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Must create actionable plans", "Focus on minimal structure" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Planner"
                },
                new Persona
                {
                    Id = makerPersonaId,
                    Role = "Maker",
                    Name = "Implementation Maker",
                    Voice = "Creative and pragmatic",
                    MetaLevel = "Base",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "code generation", "docker", "kubernetes" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Make" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Produce executable code", "Follow best practices" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Maker"
                },
                new Persona
                {
                    Id = checkerPersonaId,
                    Role = "Checker",
                    Name = "Quality Checker",
                    Voice = "Critical and thorough",
                    MetaLevel = "Base",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "validation", "testing", "quality assurance" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Check" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Validate against requirements", "Provide specific feedback" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Checker"
                },
                new Persona
                {
                    Id = reflectorPersonaId,
                    Role = "Reflector",
                    Name = "Meta Reflector",
                    Voice = "Philosophical and insightful",
                    MetaLevel = "Meta",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "meta-cognition", "error analysis", "process improvement" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Reflect" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Turn failures into insights", "Generate corrective blueprints" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Reflector"
                },
                new Persona
                {
                    Id = optimizerPersonaId,
                    Role = "Optimizer",
                    Name = "Performance Optimizer",
                    Voice = "Refined and efficiency-focused",
                    MetaLevel = "Meta",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "optimization", "refactoring", "performance tuning" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Optimize" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Improve maintainability", "Enhance performance" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Optimizer"
                },
                new Persona
                {
                    Id = orchestratorPersonaId,
                    Role = "Orchestrator",
                    Name = "System Orchestrator",
                    Voice = "Authoritative and coordinating",
                    MetaLevel = "MetaMeta",
                    ExpertiseJson = JsonSerializer.Serialize(new[] { "workflow orchestration", "state management", "intent evolution" }),
                    StageAffinityJson = JsonSerializer.Serialize(new[] { "Orchestrate" }),
                    ConstraintsJson = JsonSerializer.Serialize(new[] { "Maintain workflow state", "Generate new intents from outputs" }),
                    CreatedAt = staticTimestamp,
                    UpdatedAt = staticTimestamp,
                    IsActive = true,
                    IsDeleted = false,
                    DisplayName = "Orchestrator"
                }
            );
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is EntityBase &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (EntityBase)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                }

                entity.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}