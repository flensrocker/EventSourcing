using Flensrocker.EventSourcing.Orleans.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Orleans.Client;

public static class IdentityOrleansClientExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityOrleansClient()
    {
      services.AddCommandHandlerGrain<UserCommand>();
      services.AddMappingGrain<IEmailUserMappingGrain>();

      return services;
    }
  }
}
