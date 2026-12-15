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
    public string? Username { get; init; }
    public string? AuthMethod { get; init; }
    public string? Secret { get; init; }
  }

  public record SignUpDto
  {
    public string? Username { get; init; }
    public string? DisplayName { get; init; }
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
            .SignIn.Create(username: dto.Username, authMethod: dto.AuthMethod, secret: dto.Secret)
            .Pipe(request =>
              context.RequestServices.HandleRequestAsync<AuthRequest, AuthResponse>(
                request.NormalizedUsername,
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
          // TODO Send SignOut to backend? Where to get NormalizedEmail? Special Claim?
          await context.SignOutAsync(IdentityWebApiConstants.AuthenticationScheme);

          return TypedResults.Ok();
        })
        .AllowAnonymous();

      builder
        .MapPost("sign-up", static async (HttpContext context, [FromBody] SignUpDto dto) =>
        {
          return await AuthRequest
            .SignUp.Create(username: dto.Username, displayName: dto.DisplayName, authMethod: dto.AuthMethod, secret: dto.Secret)
            .Pipe(request =>
              context.RequestServices.HandleRequestAsync<AuthRequest, AuthResponse>(
                request.NormalizedUsername,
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
    return authResponse switch
    {
      AuthResponse.SignIn signInResponse => signInResponse.User,
      AuthResponse.SignUp signUpResponse => signUpResponse.User,
      _ => new DomainResult.InternalError("Unknown response type"),
    };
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
