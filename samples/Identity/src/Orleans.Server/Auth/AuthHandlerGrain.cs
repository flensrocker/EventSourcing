using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;
using Flensrocker.Identity.Orleans.Client.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.Identity.Orleans.Server.Auth;

public class AuthHandlerGrain : Grain, IAuthHandlerGrain
{
  public async Task<DomainResult<AuthResponse.SignIn>> SignIn(AuthRequest.SignIn request, CancellationToken cancellationToken)
  {
    await using var requestScope = GetAuthHandler(out var authHandler);
    return await authHandler.SignIn(request, cancellationToken);
  }

  public async Task<DomainResult<AuthResponse.SignUp>> SignUp(AuthRequest.SignUp request, CancellationToken cancellationToken)
  {
    await using var requestScope = GetAuthHandler(out var authHandler);
    return await authHandler.SignUp(request, cancellationToken);
  }

  private AsyncServiceScope GetAuthHandler(out IAuthHandler authHandler)
  {
    var requestScope = ServiceProvider.CreateAsyncScope();
    authHandler = requestScope.ServiceProvider.GetRequiredService<IAuthHandler>();

    return requestScope;
  }
}
