using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.Abstractions.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Flensrocker.Identity.WebApi.Auth;

public static class AuthEndpoints
{
  public record SignInDto
  {
    public string? Email { get; init; }
    public string? AuthMethod { get; init; }
    public string? Secret { get; init; }
  }

  public record SignUpDto
  {
    public string? DisplayName { get; init; }
    public string? Email { get; init; }
    public string? AuthMethod { get; init; }
    public string? Secret { get; init; }
  }

  extension<TBuilder>(TBuilder builder)
    where TBuilder : IEndpointRouteBuilder
  {
    public TBuilder MapAuth()
    {
      builder
        .MapPost("sign-in", static async (HttpContext context, [FromBody] SignInDto dto) =>
        {
          return await AuthRequest
            .SignIn.Create(email: dto.Email, authMethod: dto.AuthMethod, secret: dto.Secret)
            .Pipe(request =>
              context.RequestServices.HandleRequestAsync<AuthRequest, AuthResponse>(
                request.NormalizedEmail,
                request,
                context.RequestAborted
              )
            )
            .Pipe(result => GetUser(result))
            .Pipe(user => SignIn(context, user))
            .ToTypedResult();
        })
        .AllowAnonymous();

      builder
        .MapPut("sign-out", static async (HttpContext context) =>
        {
          // TODO send SignOut to backend?
          await context.SignOutAsync(IdentityWebApiConstants.AuthenticationScheme);

          return TypedResults.Ok();
        })
        .AllowAnonymous();

      builder
        .MapPost("sign-up", static async (HttpContext context, [FromBody] SignUpDto dto) =>
        {
          return await AuthRequest
            .SignUp.Create(displayName: dto.DisplayName, email: dto.Email, authMethod: dto.AuthMethod, secret: dto.Secret)
            .Pipe(request =>
              context.RequestServices.HandleRequestAsync<AuthRequest, AuthResponse>(
                request.NormalizedEmail,
                request,
                context.RequestAborted
              )
            )
            .Pipe(result => GetUser(result))
            .Pipe(user => SignIn(context, user))
            .ToTypedResult();
        })
        .AllowAnonymous();

      return builder;
    }
  }

  private static DomainResult<User> GetUser(AuthResponse authResponse)
  {
    var user = authResponse switch
    {
      AuthResponse.SignIn signInResponse => signInResponse.User,
      AuthResponse.SignUp signUpResponse => signUpResponse.User,
      _ => null,
    };

    return user is null ? new DomainResult.InternalError("Something went wrong!") : user;
  }

  private static async Task<DomainResult<object?>> SignIn(HttpContext context, User user)
  {
    var authProperties = new AuthenticationProperties { IsPersistent = true };

    await context.SignInAsync(
      IdentityWebApiConstants.AuthenticationScheme,
      user.ToClaimsPrincipal(IdentityWebApiConstants.AuthenticationScheme),
      authProperties
    );

    return DomainResult.Ok;
  }
}
