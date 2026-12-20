namespace Shared.DDD
{

    public interface IAggregrate<T>: IAggregreate, IEntity<T> 
    {
        
    }
    
    public interface IAggregreate: IEntity
    {
        IReadOnlyList<IDomainEvent> DomainEvents { get; }
        IDomainEvent[] ClearDomainEvents();

    }
}
