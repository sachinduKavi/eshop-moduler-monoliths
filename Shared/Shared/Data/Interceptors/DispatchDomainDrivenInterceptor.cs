using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.DDD;

namespace Shared.Data.Interceptors;


public class DispatchDomainDrivenInterceptor(IMediator mediator) 
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        DispatchDomainEventsAsync(eventData.Context).GetAwaiter().GetResult();
        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        await DispatchDomainEventsAsync(eventData.Context);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private async Task DispatchDomainEventsAsync(DbContext? context) 
    {
        if (context == null) return;

        var aggregate = context.ChangeTracker
                .Entries<IAggregreate>()
                .Where(a => a.Entity.DomainEvents.Any())
                .Select(a => a.Entity);

        var domainEvents = aggregate
                .SelectMany(a => a.DomainEvents)
                .ToList();

        aggregate.ToList().ForEach(a => a.ClearDomainEvents());

        foreach (var  domainEvent in domainEvents)
            await mediator.Publish(domainEvent);
    }
}