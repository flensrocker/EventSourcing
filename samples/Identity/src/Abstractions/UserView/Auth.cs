using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Abstractions;

public abstract partial record UserView
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserView.Auth)]
  public sealed record Auth : UserView, IAuthUser, IDomainEventVersionable, IUserEventProjectable
  {
    [Id(0)]
    [JsonInclude]
    public Guid UserId { get; internal set; }

    [Id(1)]
    [JsonInclude]
    public int Version { get; internal set; }

    [Id(2)]
    [JsonInclude]
    public string Username { get; internal set; } = "";

    [Id(3)]
    [JsonInclude]
    public string DisplayName { get; internal set; } = "";

    [Id(4)]
    [JsonInclude]
    public ImmutableHashSet<UserClaim> AdditionalClaims { get; internal set; } = [];

    [Id(5)]
    [JsonInclude]
    public ImmutableDictionary<string, string> AuthMethodNameHashedSecretMap { get; internal set; } = [];

    void IUserEventProjectable.Apply(DomainEventMetadata metadata, UserEvent.Registered payload)
    {
      Username = payload.Username;
      DisplayName = payload.DisplayName;
      AuthMethodNameHashedSecretMap = AuthMethodNameHashedSecretMap.SetItem(payload.AuthMethodName, payload.HashedSecret);
    }

    public void Apply(DomainEvent @event)
    {
      UserId = @event.Metadata.StreamId;
      Version = @event.Metadata.StreamVersion;

      ((IUserEventProjectable)this).ApplyUserEvent(@event);
    }
  }
}
