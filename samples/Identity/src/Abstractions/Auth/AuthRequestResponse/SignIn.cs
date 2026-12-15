using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions.Auth;

public abstract partial record AuthRequest
{
  [GenerateSerializer]
  [Alias(AuthConstants.AuthRequest.SignIn)]
  public sealed record SignIn : AuthRequest
  {
    [Id(0)]
    [JsonPropertyName("Username")]
    public required string Username { get; init; }

    [Id(1)]
    [JsonPropertyName("NormalizedUsername")]
    public required string NormalizedUsername { get; init; }

    [Id(2)]
    [JsonPropertyName("AuthMethod")]
    public required string AuthMethod { get; init; }

    [Id(3)]
    [JsonPropertyName("Secret")]
    public required string Secret { get; init; }

    private const string _errorTitle = "Invalid 'SignIn' request";
    private const string _errorDetail = "You cannot sign in.";

    public static DomainResult<SignIn> Create(string? username, string? authMethod, string? secret)
    {
      // TODO aggreagte all errors
      return IdentityExtensions
        .ValidateUsername(username, _errorTitle, _errorDetail, nameof(Username))
        .Pipe(
          (validatedUsername) =>
            IdentityExtensions
              .ValidateAuthMethod(authMethod, _errorTitle, _errorDetail, nameof(AuthMethod))
              .Pipe(validatedAuthMethod =>
                IdentityExtensions
                  .ValidateSecret(validatedAuthMethod, secret, _errorTitle, _errorDetail, nameof(Secret))
                  .Pipe(validatedSecret =>
                    DomainResult.Success(
                      new SignIn
                      {
                        Username = validatedUsername.Username,
                        NormalizedUsername = validatedUsername.NormalizedUsername,
                        AuthMethod = validatedAuthMethod,
                        Secret = validatedSecret,
                      }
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
  [Alias(AuthConstants.AuthResponse.SignIn)]
  public sealed record SignIn : AuthResponse
  {
    [Id(0)]
    [JsonPropertyName("User")]
    public required User User { get; init; }
  }
}
