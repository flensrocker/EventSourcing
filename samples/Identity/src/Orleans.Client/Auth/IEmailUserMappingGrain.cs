using System.Security.Claims;

namespace Flensrocker.Identity.Orleans.Client.Auth;

public abstract record EmailUserRequest
{
  private EmailUserRequest() { }

  public sealed record KnockOn : EmailUserRequest
  {
    public required string Email { get; init; }
  }

  public sealed record SignIn : EmailUserRequest
  {
    public required string Email { get; init; }
    public required string Secret { get; init; }
  }

  public sealed record SignUp : EmailUserRequest
  {
    public required string DisplayName { get; init; }
    public required string Email { get; init; }
    public required string Secret { get; init; }
  }
}

public abstract record EmailUserResponse
{
  private EmailUserResponse() { }

  public sealed record KnockOn : EmailUserResponse
  {
    public required Guid UserId { get; init; }
  }

  public sealed record SignIn : EmailUserResponse
  {
    public required ClaimsPrincipal User { get; init; }
  }

  public sealed record SignUp : EmailUserResponse
  {
    public required ClaimsPrincipal User { get; init; }
  }
}

// Grain-Key: normalized email address
// TODO need better name, maybe shape like ICommandHandlerGrain?
public interface IEmailUserMappingGrain : IGrainWithStringKey
{
  Task<DomainResult<EmailUserResponse.KnockOn>> KnockOn(EmailUserRequest.KnockOn request);
  Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request);
  Task SignOut();
  Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request);
}
