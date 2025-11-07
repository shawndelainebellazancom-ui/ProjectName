using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using ProjectName.Infrastructure.Persistence;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class ConstraintConfiguration : IEntityTypeConfiguration<Constraint>
{
    public void Configure(EntityTypeBuilder<Constraint> builder)
    {
        builder.ToTable("Constraints");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Description).HasMaxLength(1000);
        builder.Property(c => c.ConstraintType).HasMaxLength(100);

        builder.Property(c => c.BoundariesJson).HasColumnType("jsonb");
        builder.Property(c => c.RequirementsJson).HasColumnType("jsonb");
        builder.Property(c => c.MetadataJson).HasColumnType("jsonb");

        // Relationships
        builder.HasOne(c => c.Persona)
               .WithMany()
               .HasForeignKey(c => c.PersonaId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(c => c.Intent)
               .WithMany()
               .HasForeignKey(c => c.IntentId)
               .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(c => c.ConstraintType);
        builder.HasIndex(c => c.PersonaId);
        builder.HasIndex(c => c.IntentId);
    }
}
