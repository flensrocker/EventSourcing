using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions.Auth;

public interface IAuthHandler
{
  Task<DomainResult<AuthResponse.SignIn>> SignIn(AuthRequest.SignIn request, CancellationToken cancellationToken);
  Task<DomainResult<AuthResponse.SignUp>> SignUp(AuthRequest.SignUp request, CancellationToken cancellationToken);
}
