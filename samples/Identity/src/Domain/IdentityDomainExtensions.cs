using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;
using Flensrocker.Identity.Domain.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Domain;

public static class IdentityDomainExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentity()
    {
      services.AddScoped<AuthHandler>();
      services.AddScoped<IAuthHandler>(sp => sp.GetRequiredService<AuthHandler>());

      services.AddScoped<UserCommandHandler>();
      services.AddScoped<ICommandHandler<UserEvent, UserCommand, UserCommandState>>(sp => sp.GetRequiredService<UserCommandHandler>());

      return services;
    }
  }
}
