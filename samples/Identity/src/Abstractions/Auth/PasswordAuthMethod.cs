using Flensrocker.EventSourcing.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Flensrocker.Identity.Abstractions.Auth;

public class PasswordAuthMethod(IPasswordHasher<IAuthUser> passwordHasher) : INamedAuthMethod
{
  static string INamedAuthMethod.Name { get; } = AuthConstants.AuthMethodPassword;

  private readonly IPasswordHasher<IAuthUser> _passwordHasher = passwordHasher;

  async Task<DomainResult<object?>> IAuthMethod.VerifySecret(
    IAuthUser user,
    string hashedSecret,
    string secret,
    CancellationToken cancellationToken
  )
  {
    return _passwordHasher.VerifyHashedPassword(user, hashedSecret, secret) == PasswordVerificationResult.Failed
      ? new DomainResult.BadRequest("Invalid password")
      : DomainResult.Ok;
  }

  Task<DomainResult<string>> IAuthMethod.HashSecret(IAuthUser user, string secret, CancellationToken cancellationToken)
  {
    return Task.FromResult(DomainResult.Success(_passwordHasher.HashPassword(user, secret)));
  }
}

public static class PasswordAuthMethodExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddPasswordAuthMethod()
    {
      services.TryAddScoped<IPasswordHasher<IAuthUser>, PasswordHasher<IAuthUser>>();

      return services.AddAuthMethod<PasswordAuthMethod>();
    }
  }
}
