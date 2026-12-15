using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions.Auth;

public abstract partial record AuthRequest
{
  [GenerateSerializer]
  [Alias(AuthConstants.AuthRequest.SignUp)]
  public sealed record SignUp : AuthRequest
  {
    [Id(0)]
    [JsonPropertyName("DisplayName")]
    public required string DisplayName { get; init; }

    [Id(1)]
    [JsonPropertyName("Username")]
    public required string Username { get; init; }

    [Id(2)]
    [JsonPropertyName("NormalizedUsername")]
    public required string NormalizedUsername { get; init; }

    [Id(3)]
    [JsonPropertyName("AuthMethod")]
    public required string AuthMethod { get; init; }

    [Id(4)]
    [JsonPropertyName("Secret")]
    public required string Secret { get; init; }

    private const string _errorTitle = "Invalid 'SignUp' request";
    private const string _errorDetail = "You cannot sign up.";

    public static DomainResult<SignUp> Create(string? username, string? displayName, string? authMethod, string? secret)
    {
      // TODO aggreagte all errors
      return IdentityExtensions
        .ValidateUsername(username, _errorTitle, _errorDetail, nameof(Username))
        .Pipe(
          (validatedUsername) =>
            IdentityExtensions
              .ValidateDisplayName(displayName, _errorTitle, _errorDetail, nameof(DisplayName))
              .Pipe(validatedDisplayName =>
                IdentityExtensions
                  .ValidateAuthMethod(authMethod, _errorTitle, _errorDetail, nameof(AuthMethod))
                  .Pipe(validatedAuthMethod =>
                    IdentityExtensions
                      .ValidateSecret(validatedAuthMethod, secret, _errorTitle, _errorDetail, nameof(Secret))
                      .Pipe(validatedSecret =>
                        DomainResult.Success(
                          new SignUp
                          {
                            DisplayName = validatedDisplayName,
                            Username = validatedUsername.Username,
                            NormalizedUsername = validatedUsername.NormalizedUsername,
                            AuthMethod = validatedAuthMethod,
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

public abstract partial record AuthResponse
{
  [GenerateSerializer]
  [Alias(AuthConstants.AuthResponse.SignUp)]
  public sealed record SignUp : AuthResponse
  {
    [Id(0)]
    [JsonPropertyName("User")]
    public required User User { get; init; }
  }
}
