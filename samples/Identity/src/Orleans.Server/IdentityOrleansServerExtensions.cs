using Flensrocker.EventSourcing.Orleans.Abstractions;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Server;

public static class IdentityOrleansServerExtensions
{
  extension(ISiloBuilder siloBuilder)
  {
    public ISiloBuilder AddIdentityOrleans()
    {
      siloBuilder.Services.AddCommandHandlerGrain<UserCommand>();

      return siloBuilder;
    }
  }
}
