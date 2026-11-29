using System.Collections.Immutable;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Domain;

[GenerateSerializer]
[Alias($"{IdentityConstants.UserCommand.Base}State")]
public sealed class UserCommandState : IDomainEventVersionable, IUserEventProjectable
{
  [Id(0)]
  public int Version { get; private set; }

  [Id(1)]
  public ImmutableHashSet<string> UnconfirmedEmails { get; private set; } = [];

  [Id(2)]
  public ImmutableHashSet<string> ConfirmedEmails { get; private set; } = [];

  void IUserEventProjectable.Apply(DomainEventMetadata metadata, UserEvent.Confirmed payload)
  {
    UnconfirmedEmails = UnconfirmedEmails.Remove(payload.Email);
    ConfirmedEmails = ConfirmedEmails.Add(payload.Email);
  }

  void IUserEventProjectable.Apply(DomainEventMetadata metadata, UserEvent.Registered payload)
  {
    UnconfirmedEmails = UnconfirmedEmails.Add(payload.Email);
  }

  public void Apply(DomainEvent @event)
  {
    Version = @event.Metadata.StreamVersion;

    ((IUserEventProjectable)this).ApplyUserEvent(@event);
  }
}
