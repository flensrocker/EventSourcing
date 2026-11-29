using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// TODO move to Abstractions

[GenerateSerializer]
[Alias($"{IdentityConstants.Module}_EmailUserRequest")]
public abstract record EmailUserRequest
{
  private EmailUserRequest() { }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserRequest_SignIn")]
  public sealed record SignIn : EmailUserRequest
  {
    [Id(0)]
    public required string Email { get; init; }

    [Id(1)]
    public required string NormalizedEmail { get; init; }

    [Id(2)]
    public required string AuthMethod { get; init; }

    [Id(3)]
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

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserRequest_SignUp")]
  public sealed record SignUp : EmailUserRequest
  {
    [Id(0)]
    public required string DisplayName { get; init; }

    [Id(1)]
    public required string Email { get; init; }

    [Id(2)]
    public required string NormalizedEmail { get; init; }

    [Id(3)]
    public required string AuthMethod { get; init; }

    [Id(4)]
    public required string Secret { get; init; }

    private const string _errorTitle = "Invalid 'SignUp' request";
    private const string _errorDetail = "You cannot sign up.";

    public static DomainResult<SignUp> Create(string? displayName, string? email, string? authMethod, string? secret)
    {
      // TODO aggreagte all errors
      return IdentityExtensions
        .ValidateDisplayName(displayName, _errorTitle, _errorDetail, nameof(DisplayName))
        .Pipe(validatedDisplayName =>
          IdentityExtensions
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
                          new SignUp
                          {
                            DisplayName = validatedDisplayName,
                            Email = validatedEmail.Email,
                            NormalizedEmail = validatedEmail.NormalizedEmail,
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

[GenerateSerializer]
[Alias($"{IdentityConstants.Module}_EmailUserResponse")]
public abstract record EmailUserResponse
{
  private EmailUserResponse() { }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserResponse_SignIn")]
  public sealed record SignIn : EmailUserResponse
  {
    [Id(0)]
    public required User User { get; init; }
  }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserResponse_SignUp")]
  public sealed record SignUp : EmailUserResponse
  {
    [Id(0)]
    public required User User { get; init; }
  }
}

// Grain-Key: normalized email address
// TODO need better name, maybe shape like ICommandHandlerGrain?
public interface IEmailUserMappingGrain : IGrainWithStringKey
{
  Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken);
  Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken);
}
