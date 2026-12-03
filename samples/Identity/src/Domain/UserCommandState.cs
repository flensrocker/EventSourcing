using System.Collections.Immutable;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain;

[GenerateSerializer]
[Alias($"{IdentityConstants.UserCommand.Base}State")]
public sealed class UserCommandState : IAuthUser, IDomainEventVersionable, IUserEventProjectable
{
  [Id(0)]
  public Guid UserId { get; private set; }

  [Id(1)]
  public int Version { get; private set; }

  [Id(2)]
  public ImmutableHashSet<string> UnconfirmedEmails { get; private set; } = [];

  [Id(3)]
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
    UserId = @event.Metadata.StreamId;
    Version = @event.Metadata.StreamVersion;

    ((IUserEventProjectable)this).ApplyUserEvent(@event);
  }
}
