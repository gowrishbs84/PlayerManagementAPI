using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerManagement.Domain.Common;
using PlayerManagement.Domain.Entities;
using PlayerManagement.Infrastructure.Persistence.Configurations;
namespace PlayerManagement.Infrastructure.Persistance.Configurations
{
    public sealed class PlayerConfiguration : AuditableEntityConfiguration<Player>
    {
        public override void Configure(EntityTypeBuilder<Player> builder) 
        {
            base.Configure(builder);

            builder.ToTable("players");

            builder.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Country)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(320)
                .IsRequired();

            builder.Property(x => x.PhoneNumber)
                .HasMaxLength(30);

            builder.Property(x => x.HeightCm)
                .HasPrecision(5, 2);

            builder.Property(x => x.WeightKg)
                .HasPrecision(5, 2);

            builder.Property(x => x.CreatedBy)
                .HasMaxLength(200);

            builder.Property(x => x.ModifiedBy)
                .HasMaxLength(200);

            builder.Property(x => x.InstanceId)
                .HasMaxLength(200);

            builder.Property(x => x.Gender)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasIndex(x => x.Email)
                .IsUnique();

            builder.Property(x => x.RowVersion)
                .IsRowVersion();
        }
    }
}
