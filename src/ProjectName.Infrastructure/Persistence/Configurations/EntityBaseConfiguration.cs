using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectName.Infrastructure.Persistence.Configurations
{
    public abstract class EntityBaseConfiguration<T> : IEntityTypeConfiguration<T> where T : class
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey("Id");
            builder.Property("Id").IsRequired().ValueGeneratedNever();

            builder.Property("CreatedAt").IsRequired();
            builder.Property("UpdatedAt").IsRequired();
            builder.Property("IsActive").IsRequired();

            builder.Property("DisplayName").HasMaxLength(200);
        }
    }
}
