using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions;

[JsonDerivedType(typeof(Confirm), IdentityConstants.UserCommand.Confirm)]
public abstract partial record UserCommand
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserCommand.Confirm)]
  public sealed record Confirm : UserCommand
  {
    [Id(0)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }

    [JsonConstructor]
    internal Confirm() { }

    private const string _errorTitle = "Invalid 'Confirm' command";
    private const string _errorDetail = "The user cannot be confirmed.";

    public static DomainResult<Confirm> Create(string? email)
    {
      return IdentityExtensions
        .ValidateEmail(email, _errorTitle, _errorDetail, nameof(Email))
        .Pipe((validatedEmail) => DomainResult.Success(new Confirm { Email = validatedEmail.Email }));
    }
  }
}
