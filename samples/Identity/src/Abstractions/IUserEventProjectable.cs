using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions;

public interface IUserEventProjectable : IDomainEventProjectable
{
  void Apply(DomainEventMetadata metadata, UserEvent.Confirmed payload);
  void Apply(DomainEventMetadata metadata, UserEvent.Registered payload);

  void ApplyUserEvent(DomainEvent @event)
  {
    switch (@event.Payload)
    {
      case UserEvent.Confirmed payload:
        Apply(@event.Metadata, payload);
        break;
      case UserEvent.Registered payload:
        Apply(@event.Metadata, payload);
        break;
    }
  }
}
