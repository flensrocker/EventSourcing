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
}
