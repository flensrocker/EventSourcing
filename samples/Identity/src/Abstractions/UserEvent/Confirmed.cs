using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[JsonDerivedType(typeof(Confirmed), IdentityConstants.UserEvent.Confirmed)]
public abstract partial record UserEvent
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserEvent.Confirmed)]
  public sealed record Confirmed : UserEvent
  {
    [Id(0)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }
  }
}
