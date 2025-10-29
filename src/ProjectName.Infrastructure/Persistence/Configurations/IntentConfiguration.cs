using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectName.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations
{
    public class IntentConfiguration : EntityBaseConfiguration<Intent>
    {
        public override void Configure(EntityTypeBuilder<Intent> builder)
        {
            base.Configure(builder);

            builder.ToTable("Intents");


            builder.Property(i => i.Goal).IsRequired().HasMaxLength(500);
            builder.Property(i => i.Scope).IsRequired().HasMaxLength(200);
            builder.Property(i => i.Level).IsRequired();

            builder.HasOne<Intent>()
                   .WithMany()
                   .HasForeignKey(i => i.ParentIntentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
