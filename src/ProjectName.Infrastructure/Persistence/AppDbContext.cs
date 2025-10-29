using Microsoft.EntityFrameworkCore;
using ProjectName.Domain.Entities;

namespace ProjectName.Infrastructure.Persistence
{

    namespace ProjectName.Infrastructure.Persistence
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            // === DbSets for all aggregate roots / entities ===
            public DbSet<Constraint> Constraints => Set<Constraint>();
            public DbSet<Context> Contexts => Set<Context>();
            public DbSet<Cycle> Cycles => Set<Cycle>();
            public DbSet<Format> Formats => Set<Format>();
            public DbSet<Intent> Intents => Set<Intent>();
            public DbSet<Persona> Personas => Set<Persona>();
            public DbSet<Plugin> Plugins => Set<Plugin>();
            public DbSet<Prompt> Prompts => Set<Prompt>();
            public DbSet<Thought> Thoughts => Set<Thought>();

            // === Model configuration ===
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Automatically apply all IEntityTypeConfiguration<T> classes
                // from the Infrastructure assembly (your Configurations folder)
                modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            }
        }
    }
}
