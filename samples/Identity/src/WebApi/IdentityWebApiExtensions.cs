using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.WebApi;

public static class IdentityWebApiExtensions
{
  public const string AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;

  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityWebApi()
    {
      services
        .AddAuthentication(AuthenticationScheme)
        .AddCookie(options =>
        {
          options.AccessDeniedPath = "/identity/auth/forbidden";
          options.LoginPath = "/identity/auth/signin";
          options.LogoutPath = "/identity/auth/signout";
        });
      services.AddAuthorization();

      return services;
    }
  }

  extension(IApplicationBuilder app)
  {
    public IApplicationBuilder UseIdentityWebApi()
    {
      app.UseCookiePolicy(new CookiePolicyOptions { HttpOnly = HttpOnlyPolicy.Always, MinimumSameSitePolicy = SameSiteMode.Strict });
      app.UseAuthentication();
      app.UseAuthorization();

      app.UseCurrentUser();

      return app;
    }
  }

  extension(IEndpointRouteBuilder builder)
  {
    public IEndpointRouteBuilder MapIdentityWebApi()
    {
      // TODO move to Auth folder
      var authGroup = builder.MapGroup("/api/identity/auth");

      authGroup
        .MapPost("signin", static async (HttpContext context, [FromBody] AuthSignInDto dto) =>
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
              await DomainResult.TryCatch(async () =>
              {
                var authProperties = new AuthenticationProperties { IsPersistent = true };
                await context.SignInAsync(AuthenticationScheme, signInResult.User.ToClaimsPrincipal(AuthenticationScheme), authProperties);
              })
            )
            .ToTypedResult();
        })
        .AllowAnonymous();

      authGroup
        .MapPut("signout", static async (HttpContext context) =>
        {
          // TODO send SignOut to backend?
          await context.SignOutAsync(AuthenticationScheme);

          return TypedResults.Ok();
        })
        .AllowAnonymous();

      authGroup
        .MapPost("signup", static async (HttpContext context, [FromBody] AuthSignUpDto dto) =>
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
              await DomainResult.TryCatch(async () =>
              {
                var authProperties = new AuthenticationProperties { IsPersistent = true };
                await context.SignInAsync(AuthenticationScheme, signUpResult.User.ToClaimsPrincipal(AuthenticationScheme), authProperties);
              })
            )
            .ToTypedResult();
        })
        .AllowAnonymous();

      return builder;
    }
  }
}

public record AuthSignInDto
{
  public string? Email { get; init; }
  public string? Secret { get; init; }
}

public record AuthSignUpDto
{
  public string? DisplayName { get; init; }
  public string? Email { get; init; }
  public string? Secret { get; init; }
}
