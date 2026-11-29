using System.Security.Claims;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Client.Auth;

[GenerateSerializer]
[Alias($"{IdentityConstants.Module}_EmailUserRequest")]
public abstract record EmailUserRequest
{
  private EmailUserRequest() { }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserRequest_KnockOn")]
  public sealed record KnockOn : EmailUserRequest
  {
    [Id(0)]
    public required string Email { get; init; }

    [Id(1)]
    public required string NormalizedEmail { get; init; }

    private const string _errorTitle = "Invalid 'KnockOn' request";
    private const string _errorDetail = "You cannot knock on.";

    public static DomainResult<KnockOn> Create(string? email)
    {
      return IdentityExtensions
        .ValidateEmail(email, _errorTitle, _errorDetail, nameof(Email))
        .Pipe(
          (validatedEmail) =>
            DomainResult.Success(new KnockOn { Email = validatedEmail.Email, NormalizedEmail = validatedEmail.NormalizedEmail })
        );
    }
  }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserRequest_SignIn")]
  public sealed record SignIn : EmailUserRequest
  {
    [Id(0)]
    public required string Email { get; init; }

    [Id(1)]
    public required string AuthMethod { get; init; }

    [Id(2)]
    public required string Secret { get; init; }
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
    public required string AuthMethod { get; init; }

    [Id(3)]
    public required string Secret { get; init; }
  }
}

[GenerateSerializer]
[Alias($"{IdentityConstants.Module}_EmailUserResponse")]
public abstract record EmailUserResponse
{
  private EmailUserResponse() { }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserResponse_KnockOn")]
  public sealed record KnockOn : EmailUserResponse
  {
    [Id(0)]
    public required Guid UserId { get; init; }

    [Id(1)]
    public required bool IsRegistered { get; init; }

    [Id(2)]
    public required string[] AuthMethods { get; init; }
  }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserResponse_SignIn")]
  public sealed record SignIn : EmailUserResponse
  {
    [Id(0)]
    public required ClaimsPrincipal User { get; init; }
  }

  [GenerateSerializer]
  [Alias($"{IdentityConstants.Module}_EmailUserResponse_SignUp")]
  public sealed record SignUp : EmailUserResponse
  {
    [Id(0)]
    public required ClaimsPrincipal User { get; init; }
  }
}

// Grain-Key: normalized email address
// TODO need better name, maybe shape like ICommandHandlerGrain?
public interface IEmailUserMappingGrain : IGrainWithStringKey
{
  Task<DomainResult<EmailUserResponse.KnockOn>> KnockOn(EmailUserRequest.KnockOn request, CancellationToken cancellationToken);
  Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken);
  Task SignOut(CancellationToken cancellationToken);
  Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken);
}
