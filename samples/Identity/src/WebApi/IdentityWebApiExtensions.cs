using System.Security.Claims;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.WebApi;

// just a dummy implementation to mimic authenticated users
public static class IdentityWebApiExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityWebApi()
    {
      services
        .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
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
      var authGroup = builder.MapGroup("/api/identity/auth");

      authGroup
        .MapPost("knockon", static async (HttpContext context, [FromBody] AuthKnockOnDto dto) =>
        {
          return await EmailUserRequest
            .KnockOn.Create(email: dto.Email)
            .Pipe(async request =>
            {
              var mapping = context.RequestServices.GetRequiredKeyedService<IEmailUserMappingGrain>(request.NormalizedEmail);
              return await mapping.KnockOn(request, context.RequestAborted);
            })
            .Pipe(result =>
              DomainResult.Success(new AuthKnockedOnDto { IsRegistered = result.IsRegistered, AuthMethods = result.AuthMethods })
            )
            .ToTypedResult();
        })
        .AllowAnonymous();

      authGroup
        .MapPost("signin", static async Task<Results<BadRequest, NotFound, Ok>> (HttpContext context, [FromBody] AuthSignInDto request) =>
        {
          if (string.IsNullOrWhiteSpace(request.Email))
          {
            return TypedResults.BadRequest();
          }

          var user = GetUserId(request.Email);
          if (!user.HasValue)
          {
            return TypedResults.NotFound();
          }

          Claim[] claims =
          [
            new(ClaimTypes.NameIdentifier, user.Value.UserId.ToString()),
            //new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, user.Value.NormalizedEmail),
          ];
          var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
          var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

          var authProperties = new AuthenticationProperties { IsPersistent = true };
          await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, authProperties);

          return TypedResults.Ok();
        })
        .AllowAnonymous();

      authGroup
        .MapPut("signout", static async (HttpContext context) =>
        {
          await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

          return TypedResults.Ok();
        })
        .AllowAnonymous();

      authGroup
        .MapPost("signup", static async (HttpContext context, [FromBody] AuthSignUpDto dto) =>
        {
          var authenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;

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
                await context.SignInAsync(authenticationScheme, signUpResult.User.ToClaimsPrincipal(authenticationScheme), authProperties);
              })
            )
            .ToTypedResult();
        })
        .AllowAnonymous();

      return builder;
    }
  }

  private static readonly IReadOnlyDictionary<string, Guid> _emailUserIdMapping = new Dictionary<string, Guid>
  {
    { IdentityExtensions.NormalizeEmail("user1@flensrocker.de"), Guid.Parse("11669e29-b187-4d68-b461-e4b99452fa44") },
    { IdentityExtensions.NormalizeEmail("user1+1@flensrocker.de"), Guid.Parse("11669e29-b187-4d68-b461-e4b99452fa44") },
    { IdentityExtensions.NormalizeEmail("user2@flensrocker.de"), Guid.Parse("ef59b503-f7b0-4433-b4d9-cae90d972fce") },
  };

  internal static (string NormalizedEmail, Guid UserId)? GetUserId(string email)
  {
    var normalizedEmail = IdentityExtensions.NormalizeEmail(email);
    return _emailUserIdMapping.TryGetValue(normalizedEmail, out var userId) ? (normalizedEmail, userId) : null;
  }
}

public record AuthKnockOnDto
{
  public string? Email { get; init; }
}

public record AuthKnockedOnDto
{
  public required bool IsRegistered { get; init; }
  public required string[] AuthMethods { get; init; } = [];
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
