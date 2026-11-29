using System.Security.Claims;
using Flensrocker.EventSourcing.Abstractions;
using MimeKit;

namespace Flensrocker.Identity.Abstractions;

public static class IdentityExtensions
{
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

  private static readonly char[] _invalidEmailCharacters = ['\r', '\n', '\t', ' ', ',', ';'];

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
    if (email.IndexOfAny(_invalidEmailCharacters) >= 0)
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email contains invalid characters.");

    var normalizedEmail = NormalizeEmail(email);
    if (normalizedEmail.Length > EventSourcingConstants.MappingIdMaxLength)
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email is too long.");

    return (email, normalizedEmail);
  }

  public static DomainResult<string> ValidateAuthMethod(string? authMethod, string errorTitle, string errorDetail, string errorKey)
  {
    if (string.IsNullOrWhiteSpace(authMethod))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The auth-method is required.");

    if (!IdentityConstants.AllowedAuthMethods.Contains(authMethod))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "This auth-method is not supported.");

    return authMethod;
  }

  public static DomainResult<string> ValidateEmailCode(string? emailCode, string errorTitle, string errorDetail, string errorKey)
  {
    if (string.IsNullOrWhiteSpace(emailCode))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The email-code is required.");

    return emailCode;
  }

  public static DomainResult<string> ValidatePassword(string? password, string errorTitle, string errorDetail, string errorKey)
  {
    if (string.IsNullOrWhiteSpace(password))
      return new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "The password is required.");

    if (password.Length < IdentityConstants.AuthPasswordMinLength)
      return new DomainResult.ValidationProblem(
        errorTitle,
        errorDetail,
        errorKey,
        $"The password is to short, min. {IdentityConstants.AuthPasswordMinLength} needed."
      );

    return password;
  }

  public static DomainResult<string> ValidateSecret(
    string authMethod,
    string? secret,
    string errorTitle,
    string errorDetail,
    string errorKey
  )
  {
    return authMethod switch
    {
      //IdentityConstants.AuthMethodEmailCode => ValidateEmailCode(secret, errorTitle, errorDetail, errorKey),
      IdentityConstants.AuthMethodPassword => ValidatePassword(secret, errorTitle, errorDetail, errorKey),
      _ => new DomainResult.ValidationProblem(errorTitle, errorDetail, errorKey, "This auth-method is not supported."),
    };
  }

  extension(UserView.SignUp signUp)
  {
    public User ToUser()
    {
      UserClaim[] claims = [new() { Type = ClaimTypes.Name, Value = signUp.DisplayName }, .. signUp.AdditionalClaims];

      return new User { UserId = signUp.UserId, Claims = claims };
    }
  }
}
