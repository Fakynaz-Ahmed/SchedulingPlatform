using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Domain.Entities.Service>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Service> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Description).HasMaxLength(500);
            builder.Property(s => s.DurationMinutes).IsRequired();
            builder.Property(s => s.Price).IsRequired().HasColumnType("decimal(10,2)");
            builder.HasOne(s => s.Provider)
                   .WithMany()
                   .HasForeignKey(s => s.ProviderId);
        }
    }
}
