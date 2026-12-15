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
    [JsonPropertyName("Username")]
    public required string Username { get; init; }

    [Id(1)]
    [JsonPropertyName("DisplayName")]
    public required string DisplayName { get; init; }

    [Id(2)]
    [JsonPropertyName("AuthMethod")]
    public required string AuthMethodName { get; init; }

    [Id(3)]
    [JsonPropertyName("Secret")]
    public required string Secret { get; init; }

    [JsonConstructor]
    internal Register() { }

    private const string _errorTitle = "Invalid 'Register' command";
    private const string _errorDetail = "The user cannot be registered.";

    public static DomainResult<Register> Create(string? username, string? displayName, string? authMethodName, string? secret)
    {
      return IdentityExtensions
        .ValidateUsername(username, _errorTitle, _errorDetail, nameof(Username))
        .Pipe(validatedUsername =>
          IdentityExtensions
            .ValidateDisplayName(displayName, _errorTitle, _errorDetail, nameof(DisplayName))
            .Pipe(validatedDisplayName =>
              IdentityExtensions
                .ValidateAuthMethod(authMethodName, _errorTitle, _errorDetail, nameof(AuthMethodName))
                .Pipe(validatedAuthMethod =>
                  IdentityExtensions
                    .ValidateSecret(validatedAuthMethod, secret, _errorTitle, _errorDetail, nameof(Secret))
                    .Pipe(validatedSecret =>
                      DomainResult.Success(
                        new Register
                        {
                          DisplayName = validatedDisplayName,
                          Username = validatedUsername.Username,
                          AuthMethodName = validatedAuthMethod,
                          Secret = validatedSecret,
                        }
                      )
                    )
                )
            )
        );
    }
  }
}
