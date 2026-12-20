using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DDD
{
    public abstract class Aggregrate<TId>: Entity<TId>, IAggregrate<TId>
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

        public IDomainEvent[] ClearDomainEvents() 
        {
            IDomainEvent[] domainEvents = _domainEvents.ToArray();
            _domainEvents.Clear();
            return domainEvents;
        }
    }
}
