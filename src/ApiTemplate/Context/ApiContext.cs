using ApiTemplate.Core.Entities;
using ApiTemplate.Services.Auth;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ApiTemplate.Context;

public class ApiContext(
    DbContextOptions<ApiContext> options,
    ICurrentUserService currentUserService)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApiContext).Assembly);

        foreach (var entityType in builder.Model.GetEntityTypes().Where(x => typeof(IOwnedByUser).IsAssignableFrom(x.ClrType)))
        {
            builder.Entity(entityType.ClrType).HasQueryFilter(FilterByUserId(entityType.ClrType));
        }
    }

    private LambdaExpression FilterByUserId(Type entityType)
    {
        var parameter = Expression.Parameter(entityType, "e");
        var body = Expression.Equal(
            Expression.Property(parameter, nameof(IOwnedByUser.UserId)),
            Expression.Property(Expression.Constant(currentUserService), nameof(ICurrentUserService.UserId))
        );
        return Expression.Lambda(body, parameter);
    }

    public override int SaveChanges()
    {
        var addedEntities = ChangeTracker.Entries().Where(e => e.Entity is Entity && e.State == EntityState.Added);

        foreach (var entry in addedEntities)
        {
            entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
        }

        var updatedEntities = ChangeTracker.Entries().Where(e => e.Entity is Entity && e.State == EntityState.Modified);

        foreach (var entry in updatedEntities)
        {
            entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
        }

        var deletedEntities = ChangeTracker.Entries().Where(e => e.Entity is SoftDeleteEntity && e.State == EntityState.Deleted);

        foreach (var entry in deletedEntities)
        {
            entry.State = EntityState.Modified;
            entry.Property("DeletedAt").CurrentValue = DateTime.UtcNow;
        }

        return base.SaveChanges();
    }
}
