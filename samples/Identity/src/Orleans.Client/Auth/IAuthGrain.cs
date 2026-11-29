using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// Grain-Key: normalized email address
public interface IAuthGrain : IGrainWithStringKey
{
  Task<DomainResult<AuthResponse.SignIn>> SignIn(AuthRequest.SignIn request, CancellationToken cancellationToken);
  Task<DomainResult<AuthResponse.SignUp>> SignUp(AuthRequest.SignUp request, CancellationToken cancellationToken);
}
