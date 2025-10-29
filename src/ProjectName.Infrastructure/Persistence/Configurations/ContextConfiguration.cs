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
    public class ContextConfiguration : EntityBaseConfiguration<Context>
    {
        public override void Configure(EntityTypeBuilder<Context> builder)
        {
            base.Configure(builder);

            builder.ToTable("Contexts");
            builder.HasOne<Persona>()
                   .WithMany()
                   .HasForeignKey(c => c.PersonaId);

            builder.HasOne<Intent>()
                   .WithMany()
                   .HasForeignKey(c => c.IntentId);
        }
    }

}
