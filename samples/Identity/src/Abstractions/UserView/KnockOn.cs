using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions;

public abstract partial record UserView
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserView.KnockOn)]
  public sealed record KnockOn : UserView, IDomainEventVersionable, IUserEventProjectable
  {
    [Id(0)]
    [JsonInclude]
    public Guid UserId { get; internal set; }

    [Id(1)]
    [JsonInclude]
    public int Version { get; internal set; }

    [Id(2)]
    [JsonInclude]
    public bool IsRegistered { get; internal set; }

    [Id(3)]
    [JsonInclude]
    public ImmutableHashSet<string> ConfirmedNormalizedEmails { get; internal set; } = [];

    void IUserEventProjectable.Apply(DomainEventMetadata metadata, UserEvent.Confirmed payload)
    {
      ConfirmedNormalizedEmails = ConfirmedNormalizedEmails.Add(IdentityExtensions.NormalizeEmail(payload.Email));
    }

    void IUserEventProjectable.Apply(DomainEventMetadata metadata, UserEvent.Registered payload)
    {
      IsRegistered = true;
    }

    public void Apply(DomainEvent @event)
    {
      UserId = @event.Metadata.StreamId;
      Version = @event.Metadata.StreamVersion;

      ((IUserEventProjectable)this).ApplyUserEvent(@event);
    }
  }
}
