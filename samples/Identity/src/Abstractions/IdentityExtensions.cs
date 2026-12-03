using System.Security.Claims;
using EmailValidation;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;

namespace Flensrocker.Identity.Abstractions;

public static class IdentityExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddIdentityAuthMethods()
    {
      services.AddPasswordAuthMethod();

      return services;
    }
  }

  public static string NormalizeDisplayName(string displayName)
  {
    return displayName.Trim();
  }

  public static string NormalizeEmail(string email)
  {
    return MailboxAddress.EncodeAddrspec(email.Trim()).ToLowerInvariant();
  }

  extension(EventSourcingJsonSerializerOptions jsonOptions)
  {
    public EventSourcingJsonSerializerOptions AddIdentityJsonOptions() =>
      jsonOptions.Add(IdentityJsonSerializerContext.Default).Add<UserEvent>(IdentityConstants.UserEvent.Base);
  }

  private static readonly char[] _invalidDisplayNameCharacters = ['\r', '\n', '\t'];

  public static DomainResult<string> ValidateDisplayName(string? displayName, string errorTitle, string errorDetail, string errorKey)
  {
    displayName = displayName?.Trim();

    if (string.IsNullOrWhiteSpace(displayName))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The display-name is required.");
    if (displayName.Length > IdentityConstants.UserDisplayNameMaxLength)
      return new DomainResult.ValidationProblem(
        errorTitle,
        errorDetail,
        errorKey,
        $"The display-name is too long, max. {IdentityConstants.UserDisplayNameMaxLength} allowed."
      );
    if (displayName.IndexOfAny(_invalidDisplayNameCharacters) >= 0)
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The display-name contains invalid characters.");

    return displayName;
  }

  public static DomainResult<(string Email, string NormalizedEmail)> ValidateEmail(
    string? email,
    string errorTitle,
    string errorDetail,
    string errorKey
  )
  {
    email = email?.Trim();

    if (string.IsNullOrWhiteSpace(email))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email is required.");
    if (!EmailValidator.Validate(email, true, true))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email is not valid.");

    var normalizedEmail = NormalizeEmail(email);
    if (normalizedEmail.Length > EventSourcingConstants.MappingIdMaxLength)
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email is too long.");

    return (email, normalizedEmail);
  }

  public static DomainResult<string> ValidateAuthMethod(string? authMethodName, string errorTitle, string errorDetail, string errorKey)
  {
    if (string.IsNullOrWhiteSpace(authMethodName))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The auth-method is required.");

    return authMethodName;
  }

  public static DomainResult<string> ValidateSecret(
    string authMethod,
    string? secret,
    string errorTitle,
    string errorDetail,
    string errorKey
  )
  {
    if (string.IsNullOrWhiteSpace(secret))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The secret is required.");

    return authMethod switch
    {
      AuthConstants.AuthMethodPassword => secret switch
      {
        { Length: < AuthConstants.AuthPasswordMinLength } => new DomainResult.ValidationProblem(
          errorTitle,
          errorDetail,
          errorKey,
          $"The password is too short, min. {AuthConstants.AuthPasswordMinLength} needed."
        ),
        _ => secret,
      },
      _ => secret,
    };
  }

  extension(UserView.Auth authView)
  {
    public User ToUser()
    {
      UserClaim[] claims = [new() { Type = ClaimTypes.Name, Value = authView.DisplayName }, .. authView.AdditionalClaims];

      return new User { UserId = authView.UserId, Claims = claims };
    }
  }
}
