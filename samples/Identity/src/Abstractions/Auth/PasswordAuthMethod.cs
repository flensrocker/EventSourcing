using Flensrocker.EventSourcing.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Flensrocker.Identity.Abstractions.Auth;

/// <summary>
/// Marker interface for IPasswordHasher
/// </summary>
public interface IPasswordAuthMethodUser { }

internal class PasswordAuthMethodUser : IPasswordAuthMethodUser;

public class PasswordAuthMethod(IPasswordHasher<IPasswordAuthMethodUser> passwordHasher) : INamedAuthMethod
{
  public static string Name { get; } = IdentityConstants.AuthMethodPassword;

  private static readonly IPasswordAuthMethodUser _user = new PasswordAuthMethodUser();
  private readonly IPasswordHasher<IPasswordAuthMethodUser> _passwordHasher = passwordHasher;

  public async Task<DomainResult<object?>> VerifySecret(string hashedSecret, string secret, CancellationToken cancellationToken)
  {
    return _passwordHasher.VerifyHashedPassword(_user, hashedSecret, secret) == PasswordVerificationResult.Failed
      ? new DomainResult.BadRequest("Invalid password")
      : DomainResult.Ok;
  }

  public async Task<DomainResult<string>> HashSecret(string secret, CancellationToken cancellationToken)
  {
    return _passwordHasher.HashPassword(_user, secret);
  }
}

public static class PasswordAuthMethodExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddPasswordAuthMethod()
    {
      services.TryAddScoped<IPasswordHasher<IPasswordAuthMethodUser>, PasswordHasher<IPasswordAuthMethodUser>>();

      return services.AddAuthMethod<PasswordAuthMethod>();
    }
  }
}
