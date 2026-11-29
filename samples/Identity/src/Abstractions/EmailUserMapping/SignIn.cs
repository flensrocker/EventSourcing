using System.Text.Json.Serialization;
using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions;

public abstract partial record EmailUserRequest
{
  [GenerateSerializer]
  [Alias(IdentityConstants.EmailUserRequest.SignIn)]
  public sealed record SignIn : EmailUserRequest
  {
    [Id(0)]
    [JsonPropertyName("Email")]
    public required string Email { get; init; }

    [Id(1)]
    [JsonPropertyName("NormalizedEmail")]
    public required string NormalizedEmail { get; init; }

    [Id(2)]
    [JsonPropertyName("AuthMethod")]
    public required string AuthMethod { get; init; }

    [Id(3)]
    [JsonPropertyName("Secret")]
    public required string Secret { get; init; }

    private const string _errorTitle = "Invalid 'SignIn' request";
    private const string _errorDetail = "You cannot sign in.";

    public static DomainResult<SignIn> Create(string? email, string? authMethod, string? secret)
    {
      // TODO aggreagte all errors
      return IdentityExtensions
        .ValidateEmail(email, _errorTitle, _errorDetail, nameof(Email))
        .Pipe(
          (validatedEmail) =>
            IdentityExtensions
              .ValidateAuthMethod(authMethod, _errorTitle, _errorDetail, nameof(AuthMethod))
              .Pipe(validatedAuthMethod =>
                IdentityExtensions
                  .ValidateSecret(validatedAuthMethod, secret, _errorTitle, _errorDetail, nameof(Secret))
                  .Pipe(validatedSecret =>
                    DomainResult.Success(
                      new SignIn
                      {
                        Email = validatedEmail.Email,
                        NormalizedEmail = validatedEmail.NormalizedEmail,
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

public abstract partial record EmailUserResponse
{
  [GenerateSerializer]
  [Alias(IdentityConstants.EmailUserResponse.SignIn)]
  public sealed record SignIn : EmailUserResponse
  {
    [Id(0)]
    [JsonPropertyName("User")]
    public required User User { get; init; }
  }
}
