using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.Identity.WebApi.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.WebApi;

public static class IdentityWebApiExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityWebApi()
    {
      services.AddValidation();

      services
        .AddAuthentication(IdentityWebApiConstants.AuthenticationScheme)
        .AddCookie(options =>
        {
          options.LoginPath = "/identity/auth/sign-in";
          options.LogoutPath = "/identity/auth/sign-out";
          options.Events.OnRedirectToLogin = _ => Task.CompletedTask;
          options.Events.OnRedirectToAccessDenied = _ => Task.CompletedTask;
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

  extension<TBuilder>(TBuilder builder)
    where TBuilder : IEndpointRouteBuilder
  {
    public TBuilder MapIdentityWebApi()
    {
      builder.MapGroup(IdentityRoutes.AuthRoute).MapAuth();

      return builder;
    }
  }
}
