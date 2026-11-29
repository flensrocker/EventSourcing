using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.UserEvent.Base)]
[JsonDerivedType(typeof(Confirmed), IdentityConstants.UserEvent.Confirmed)]
[JsonDerivedType(typeof(Registered), IdentityConstants.UserEvent.Registered)]
public abstract record UserEvent
{
  private UserEvent() { }

  [GenerateSerializer]
  [Alias(IdentityConstants.UserEvent.Confirmed)]
  public sealed record Confirmed : UserEvent
  {
    [Id(0)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }
  }

  [GenerateSerializer]
  [Alias(IdentityConstants.UserEvent.Registered)]
  public sealed record Registered : UserEvent
  {
    [Id(0)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }
  }
}
