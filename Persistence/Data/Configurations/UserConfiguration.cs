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
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
                builder.HasKey(u => u.Id);
                builder.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
                builder.Property(u => u.PasswordHash).IsRequired();
                builder.Property(u => u.Role).IsRequired();
        }
    }
}
