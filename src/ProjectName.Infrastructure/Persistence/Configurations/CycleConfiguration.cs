using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class CycleConfiguration : IEntityTypeConfiguration<Cycle>
{
    public void Configure(EntityTypeBuilder<Cycle> builder)
    {
        builder.ToTable("Cycles");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Stage).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Status).IsRequired().HasMaxLength(50);

        builder.Property(c => c.InputJson).HasColumnType("jsonb");
        builder.Property(c => c.OutputJson).HasColumnType("jsonb");
        builder.Property(c => c.ErrorJson).HasColumnType("jsonb");
        builder.Property(c => c.MetadataJson).HasColumnType("jsonb");

        // Relationships
        builder.HasOne(c => c.Intent)
               .WithMany(i => i.Cycles)
               .HasForeignKey(c => c.IntentId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Prompt)
               .WithMany(p => p.Cycles)
               .HasForeignKey(c => c.PromptId)
               .OnDelete(DeleteBehavior.SetNull);

        // Self-referencing relationship
        builder.HasOne(c => c.ParentCycle)
               .WithMany(c => c.ChildCycles)
               .HasForeignKey(c => c.ParentCycleId)
               .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(c => c.Stage);
        builder.HasIndex(c => c.Status);
        builder.HasIndex(c => c.IntentId);
        builder.HasIndex(c => c.PromptId);
        builder.HasIndex(c => c.Timestamp);
        builder.HasIndex(c => new { c.Stage, c.Status });
    }
}
