using Flensrocker.EventSourcing.Orleans.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Orleans.Client;

public static class IdentityOrleansClientExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityOrleansClient()
    {
      services.AddCommandHandlerGrain<UserCommand>();

      services.AddRequestHandlerGrain<IRequestHandlerGrainWithStringKey<AuthRequest, AuthResponse>, AuthRequest, AuthResponse>();

      return services;
    }
  }
}
