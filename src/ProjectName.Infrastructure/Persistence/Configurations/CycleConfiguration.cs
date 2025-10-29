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
    public class CycleConfiguration : EntityBaseConfiguration<Cycle>
    {
        public override void Configure(EntityTypeBuilder<Cycle> builder)
        {
            base.Configure(builder);

            builder.ToTable("CycleEvents");

            builder.Property(e => e.Stage).IsRequired();
            builder.Property(e => e.Status).IsRequired();
            builder.Property(e => e.CreatedAt).IsRequired();

            builder.HasOne<Intent>()
                   .WithMany()
                   .HasForeignKey(e => e.IntentId);
        }
    }

}
