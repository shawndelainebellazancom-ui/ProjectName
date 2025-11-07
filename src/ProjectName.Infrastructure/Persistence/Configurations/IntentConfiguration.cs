using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations;

public class IntentConfiguration : IEntityTypeConfiguration<Intent>
{
    public void Configure(EntityTypeBuilder<Intent> builder)
    {
        builder.ToTable("Intents");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Goal).IsRequired().HasMaxLength(1000);
        builder.Property(i => i.Description).HasMaxLength(2000);
        builder.Property(i => i.Scope).IsRequired().HasMaxLength(500);
        builder.Property(i => i.Level).IsRequired().HasMaxLength(50);

        builder.Property(i => i.TagsJson).HasColumnType("jsonb");
        builder.Property(i => i.MetadataJson).HasColumnType("jsonb");

        // Self-referencing relationship
        builder.HasOne(i => i.ParentIntent)
               .WithMany(i => i.ChildIntents)
               .HasForeignKey(i => i.ParentIntentId)
               .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(i => i.Level);
        builder.HasIndex(i => i.ParentIntentId);
        builder.HasIndex(i => new { i.IsActive, i.IsDeleted });
    }
}
