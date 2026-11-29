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
      services.AddTransient<AuthHandler>();
      services.AddTransient<IAuthHandler>(sp => sp.GetRequiredService<AuthHandler>());

      services.AddTransient<UserCommandHandler>();
      services.AddTransient<ICommandHandler<UserEvent, UserCommand, UserCommandState>>(sp => sp.GetRequiredService<UserCommandHandler>());

      return services;
    }
  }
}
