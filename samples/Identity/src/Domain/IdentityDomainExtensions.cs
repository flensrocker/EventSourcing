using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Domain;

public static class IdentityDomainExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentity()
    {
      services.AddTransient<UserCommandHandler>();
      services.AddTransient<ICommandHandler<UserEvent, UserCommand, UserCommandState>>(sp => sp.GetRequiredService<UserCommandHandler>());

      return services;
    }
  }
}
