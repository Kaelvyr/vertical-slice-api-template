using ApiTemplate.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Context;

public class ApiContext(DbContextOptions<ApiContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApiContext).Assembly);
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
