using AthleteConnect.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.EntityConfigurations
{

    class UserEntityTypeConfiguration
    : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("User")
                .HasIndex(v => v.Id)
                .IsUnique();

            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.Id)
                .IsRequired();

            builder.Property(ci => ci.PhoneNumber);

            builder.Property(ci => ci.UserName)
            .IsRequired();

            builder.Ignore(ci => ci.Email)
                //.Ignore(ci => ci.NormalizedEmail)
                .Ignore(ci => ci.PasswordHash)
                .Ignore(ci => ci.TwoFactorEnabled)
                .Ignore(ci => ci.LockoutEnd)
                .Ignore(ci => ci.LockoutEnabled)
                .Ignore(ci => ci.AccessFailedCount);


        }
    }
}
