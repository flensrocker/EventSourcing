using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions;

[JsonDerivedType(typeof(Register), IdentityConstants.UserCommand.Register)]
public abstract partial record UserCommand
{
  [GenerateSerializer]
  [Alias(IdentityConstants.UserCommand.Register)]
  public sealed record Register : UserCommand
  {
    [Id(0)]
    [JsonPropertyName("DisplayName")]
    public required string DisplayName { get; init; }

    [Id(1)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }

    [JsonConstructor]
    internal Register() { }

    private const string _errorTitle = "Invalid 'Register' command";
    private const string _errorDetail = "The user cannot be registered.";

    public static DomainResult<Register> Create(string? displayName, string? email)
    {
      return IdentityExtensions
        .ValidateDisplayName(displayName, _errorTitle, _errorDetail, nameof(DisplayName))
        .Pipe(validatedDisplayName =>
          IdentityExtensions
            .ValidateEmail(email, _errorTitle, _errorDetail, nameof(Email))
            .Pipe(validatedEmail => DomainResult.Success(new Register { DisplayName = validatedDisplayName, Email = validatedEmail.Email }))
        );
    }
  }
}
