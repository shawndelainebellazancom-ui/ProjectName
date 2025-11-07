using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        builder.ToTable("Prompts");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Version).HasMaxLength(50);
        builder.Property(p => p.MdcFilePath).HasMaxLength(500);
        builder.Property(p => p.CompiledPrompt).HasColumnType("text");
        builder.Property(p => p.MetadataJson).HasColumnType("jsonb");

        // Required relationships
        builder.HasOne(p => p.Persona)
               .WithMany(persona => persona.Prompts)
               .HasForeignKey(p => p.PersonaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Intent)
               .WithMany(intent => intent.Prompts)
               .HasForeignKey(p => p.IntentId)
               .OnDelete(DeleteBehavior.Restrict);

        // Optional relationships
        builder.HasOne(p => p.Context)
               .WithMany(context => context.Prompts)
               .HasForeignKey(p => p.ContextId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Format)
               .WithMany(format => format.Prompts)
               .HasForeignKey(p => p.FormatId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Constraint)
               .WithMany(constraint => constraint.Prompts)
               .HasForeignKey(p => p.ConstraintId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Thought)
               .WithMany(thought => thought.Prompts)
               .HasForeignKey(p => p.ThoughtId)
               .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(p => p.Version);
        builder.HasIndex(p => p.PersonaId);
        builder.HasIndex(p => p.IntentId);
        builder.HasIndex(p => p.LastExecutedAt);
        builder.HasIndex(p => new { p.IsActive, p.IsDeleted });
    }
}