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
      services.AddScoped<UserCommandHandler>();
      services.AddScoped<ICommandHandler<UserEvent, UserCommand, UserCommandState>>(sp => sp.GetRequiredService<UserCommandHandler>());

      services.AddRequestHandler<AuthHandler, AuthRequest, AuthResponse>();

      return services;
    }
  }
}
