using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlayerManagement.Domain.Common;


namespace PlayerManagement.Infrastructure.Persistence.Configurations;

public abstract class EntityConfiguration<TEntity>
    : IEntityTypeConfiguration<TEntity>
    where TEntity : PlayerManagement.Domain.Common.BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();
    }
}