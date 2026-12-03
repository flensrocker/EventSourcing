using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.Abstractions.Auth;
using Flensrocker.Identity.Orleans.Client.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.WebApi.Auth;

public static class AuthEndpoints
{
  public record SignInDto
  {
    public string? Email { get; init; }
    public string? Secret { get; init; }
  }

  public record SignUpDto
  {
    public string? DisplayName { get; init; }
    public string? Email { get; init; }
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
            .SignIn.Create(
              email: dto.Email,
              authMethod: AuthConstants.AuthMethodPassword, // TODO
              secret: dto.Secret
            )
            .Pipe(async request =>
              await context
                .RequestServices.GetRequiredKeyedService<IAuthHandlerGrain>(request.NormalizedEmail)
                .SignIn(request, context.RequestAborted)
            )
            .Pipe(async result => await SignIn(context, result.User))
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
            .SignUp.Create(
              displayName: dto.DisplayName,
              email: dto.Email,
              authMethod: AuthConstants.AuthMethodPassword, // TODO
              secret: dto.Secret
            )
            .Pipe(async request =>
              await context
                .RequestServices.GetRequiredKeyedService<IAuthHandlerGrain>(request.NormalizedEmail)
                .SignUp(request, context.RequestAborted)
            )
            .Pipe(async result => await SignIn(context, result.User))
            .ToTypedResult();
        })
        .AllowAnonymous();

      return builder;
    }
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
