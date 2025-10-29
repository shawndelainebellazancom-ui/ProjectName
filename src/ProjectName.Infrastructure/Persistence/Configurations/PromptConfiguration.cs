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
    public class PromptConfiguration : EntityBaseConfiguration<Prompt>
    {
        public override void Configure(EntityTypeBuilder<Prompt> builder)
        {
            base.Configure(builder);

            builder.ToTable("Prompts");

            builder.HasOne(p => p.Persona).WithMany();
            builder.HasOne(p => p.Intent).WithMany();
            builder.HasOne(p => p.Context).WithMany();
            builder.HasOne(p => p.Format).WithMany();
            builder.HasOne(p => p.Constraints).WithMany();
            builder.HasOne(p => p.Thought).WithMany();
        }
    }

}
