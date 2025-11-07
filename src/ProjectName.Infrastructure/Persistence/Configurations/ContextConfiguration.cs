using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class ContextConfiguration : IEntityTypeConfiguration<Context>
{
    public void Configure(EntityTypeBuilder<Context> builder)
    {
        builder.ToTable("Contexts");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.BackgroundJson).HasColumnType("jsonb");
        builder.Property(c => c.EnvironmentJson).HasColumnType("jsonb");
        builder.Property(c => c.ConstraintsJson).HasColumnType("jsonb");
        builder.Property(c => c.DependenciesJson).HasColumnType("jsonb");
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
        builder.HasIndex(c => c.PersonaId);
        builder.HasIndex(c => c.IntentId);
    }
}