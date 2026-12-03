using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions.Auth;

public interface IAuthMethod
{
  // TODO needs a better API for different auth-methods, for now just think "password"
  Task<DomainResult<object?>> VerifySecret(IAuthUser user, string hashedSecret, string secret, CancellationToken cancellationToken);
  Task<DomainResult<string>> HashSecret(IAuthUser user, string secret, CancellationToken cancellationToken);
}

public interface INamedAuthMethod : IAuthMethod
{
  public static abstract string Name { get; }
}
