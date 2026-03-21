using ApiTemplate.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiTemplate.Context.Configurations;

public class BaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);
    }
}

public class SoftDeleteBaseConfiguration<TEntity> : BaseConfiguration<TEntity>, IEntityTypeConfiguration<TEntity>
    where TEntity : SoftDeleteEntity
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
