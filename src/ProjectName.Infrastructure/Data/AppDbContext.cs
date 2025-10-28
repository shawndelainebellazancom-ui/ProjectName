using Microsoft.EntityFrameworkCore;
using ProjectName.Domain.Entities;

namespace ProjectName.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Intent> Intents => Set<Intent>();
    public DbSet<Context> Contexts => Set<Context>();
    public DbSet<Format> Formats => Set<Format>();
    public DbSet<Constraint> Constraints => Set<Constraint>();
    public DbSet<Thought> Thoughts => Set<Thought>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enable pgvector extension
        modelBuilder.HasPostgresExtension("vector");

        // Prompt
        modelBuilder.Entity<Prompt>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Version).HasMaxLength(50);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasOne(e => e.Persona)
                .WithMany(p => p.Prompts)
                .HasForeignKey(e => e.PersonaId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Intent)
                .WithMany(i => i.Prompts)
                .HasForeignKey(e => e.IntentId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Context)
                .WithMany(c => c.Prompts)
                .HasForeignKey(e => e.ContextId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Format)
                .WithMany(f => f.Prompts)
                .HasForeignKey(e => e.FormatId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Thought)
                .WithMany(t => t.Prompts)
                .HasForeignKey(e => e.ThoughtId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Constraints)
                .WithOne(c => c.Prompt)
                .HasForeignKey(c => c.PromptId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Persona
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Expertise).HasMaxLength(1000);
            entity.Property(e => e.Voice).HasMaxLength(1000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Intent
        modelBuilder.Entity<Intent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Goal).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Context
        modelBuilder.Entity<Context>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Background).HasMaxLength(2000);
            entity.Property(e => e.Constraints).HasMaxLength(2000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Format
        modelBuilder.Entity<Format>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OutputStructure).HasMaxLength(2000);
            entity.Property(e => e.Rules).HasMaxLength(2000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Constraint
        modelBuilder.Entity<Constraint>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Boundary).HasMaxLength(500);
            entity.Property(e => e.Requirements).HasMaxLength(2000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // Thought
        modelBuilder.Entity<Thought>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReasoningProcess).HasMaxLength(2000);
            entity.Property(e => e.Steps).HasMaxLength(2000);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}