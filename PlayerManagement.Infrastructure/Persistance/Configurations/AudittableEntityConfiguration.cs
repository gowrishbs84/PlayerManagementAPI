using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerManagement.Domain.Common;

namespace PlayerManagement.Infrastructure.Persistence.Configurations;

public abstract class AuditableEntityConfiguration<TEntity>
    : EntityConfiguration<TEntity>
    where TEntity : AuditableEntity
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.CreatedDt)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(200);

        builder.Property(x => x.ModifiedDt);

        builder.Property(x => x.ModifiedBy)
            .HasMaxLength(200);

        builder.Property(x => x.InstanceId)
            .HasMaxLength(200);
    }
}