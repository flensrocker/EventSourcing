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
}
