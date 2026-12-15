using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[JsonDerivedType(typeof(Registered), IdentityConstants.UserEvent.Registered)]
public abstract partial record UserEvent
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserEvent.Registered)]
  public sealed record Registered : UserEvent
  {
    [Id(0)]
    [JsonPropertyName("Username")]
    public required string Username { get; init; }

    [Id(1)]
    [JsonPropertyName("DisplayName")]
    public required string DisplayName { get; init; }

    [Id(2)]
    [JsonPropertyName("AuthMethodName")]
    public required string AuthMethodName { get; init; }

    [Id(3)]
    [JsonPropertyName("HashedSecret")]
    public required string HashedSecret { get; init; }
  }
}
