using Flensrocker.EventSourcing.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Abstractions.Auth;

public static class AuthMethodExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddAuthMethod<TAuthMethod>()
      where TAuthMethod : class, INamedAuthMethod
    {
      services.AddKeyedScoped<TAuthMethod>(TAuthMethod.Name);
      services.AddKeyedScoped<IAuthMethod>(TAuthMethod.Name, (sp, key) => sp.GetRequiredKeyedService<TAuthMethod>(key));
      services.AddScoped<IAuthMethod>(sp => sp.GetRequiredKeyedService<TAuthMethod>(TAuthMethod.Name));

      return services;
    }
  }

  extension(IServiceProvider serviceProvider)
  {
    public DomainResult<IAuthMethod> GetAuthMethod(string name)
    {
      return serviceProvider.GetKeyedService<IAuthMethod>(name) is IAuthMethod authMethod
        ? DomainResult.Success(authMethod)
        : new DomainResult.BadRequest("Invalid auth-method");
    }
  }
}
