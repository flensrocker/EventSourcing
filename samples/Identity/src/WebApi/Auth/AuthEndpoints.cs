using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.Abstractions;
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
          return await EmailUserRequest
            .SignIn.Create(
              email: dto.Email,
              authMethod: IdentityConstants.AuthMethodPassword, // TODO
              secret: dto.Secret
            )
            .Pipe(async request =>
              await context
                .RequestServices.GetRequiredKeyedService<IEmailUserMappingGrain>(request.NormalizedEmail)
                .SignIn(request, context.RequestAborted)
            )
            .Pipe(async signInResult =>
            {
              var authProperties = new AuthenticationProperties { IsPersistent = true };
              await context.SignInAsync(
                IdentityWebApiConstants.AuthenticationScheme,
                signInResult.User.ToClaimsPrincipal(IdentityWebApiConstants.AuthenticationScheme),
                authProperties
              );

              return DomainResult.Ok;
            })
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
          return await EmailUserRequest
            .SignUp.Create(
              displayName: dto.DisplayName,
              email: dto.Email,
              authMethod: IdentityConstants.AuthMethodPassword, // TODO
              secret: dto.Secret
            )
            .Pipe(async request =>
              await context
                .RequestServices.GetRequiredKeyedService<IEmailUserMappingGrain>(request.NormalizedEmail)
                .SignUp(request, context.RequestAborted)
            )
            .Pipe(async signUpResult =>
            {
              var authProperties = new AuthenticationProperties { IsPersistent = true };
              await context.SignInAsync(
                IdentityWebApiConstants.AuthenticationScheme,
                signUpResult.User.ToClaimsPrincipal(IdentityWebApiConstants.AuthenticationScheme),
                authProperties
              );

              return DomainResult.Ok;
            })
            .ToTypedResult();
        })
        .AllowAnonymous();

      return builder;
    }
  }
}
