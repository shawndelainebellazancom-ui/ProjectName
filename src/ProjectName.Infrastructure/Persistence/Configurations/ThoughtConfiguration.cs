using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class ThoughtConfiguration : IEntityTypeConfiguration<Thought>
{
    public void Configure(EntityTypeBuilder<Thought> builder)
    {
        builder.ToTable("Thoughts");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Model).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Outcome).HasMaxLength(2000);

        builder.Property(t => t.StepsJson).HasColumnType("jsonb");
        builder.Property(t => t.BranchesJson).HasColumnType("jsonb");
        builder.Property(t => t.MetadataJson).HasColumnType("jsonb");

        // Relationships
        builder.HasOne(t => t.Persona)
               .WithMany(p => p.Thoughts)
               .HasForeignKey(t => t.PersonaId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.Intent)
               .WithMany()
               .HasForeignKey(t => t.IntentId)
               .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(t => t.Model);
        builder.HasIndex(t => t.PersonaId);
        builder.HasIndex(t => t.IntentId);
    }
}
