using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.Identity.Abstractions.Auth;

public interface IAuthMethod
{
  Task<DomainResult<object?>> VerifySecret(string hashedSecret, string secret, CancellationToken cancellationToken);

  // TODO needs a better API for different auth-methods, for now just think "password"
  Task<DomainResult<string>> HashSecret(string secret, CancellationToken cancellationToken);
}

public interface INamedAuthMethod : IAuthMethod
{
  public static abstract string Name { get; }
}
