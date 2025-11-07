using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
{
    public void Configure(EntityTypeBuilder<Persona> builder)
    {
        builder.ToTable("Personas");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Role).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Voice).HasMaxLength(500);
        builder.Property(p => p.MetaLevel).HasMaxLength(50);

        // JSON columns (PostgreSQL jsonb)
        builder.Property(p => p.ExpertiseJson).HasColumnType("jsonb");
        builder.Property(p => p.StageAffinityJson).HasColumnType("jsonb");
        builder.Property(p => p.ConstraintsJson).HasColumnType("jsonb");
        builder.Property(p => p.MetadataJson).HasColumnType("jsonb");

        // Indexes for performance
        builder.HasIndex(p => p.Role);
        builder.HasIndex(p => p.MetaLevel);
        builder.HasIndex(p => new { p.IsActive, p.IsDeleted });
    }
}