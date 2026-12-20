using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.DDD;

namespace Shared.Data.Interceptors;


public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        UpdateEntities(eventData.Context);
        return base.SavedChanges(eventData, result);
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        UpdateEntities(eventData.Context);
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateEntities(DbContext? context)
    {
        if (context == null) return;

        foreach (var entity in context.ChangeTracker.Entries<IEntity>()) 
        {
            if (entity.State == EntityState.Added) 
            {
                entity.Entity.CreatedBy = "Sachindu Created";
                entity.Entity.CreatedAt = DateTime.UtcNow;
            }

            if (entity.State == EntityState.Modified || entity.State == EntityState.Deleted || entity.State == EntityState.Added)
            {
                entity.Entity.LastModified = DateTime.UtcNow;
                entity.Entity.LastModifiedBy = "Sachindu Updated";
            }
        }
    }
}