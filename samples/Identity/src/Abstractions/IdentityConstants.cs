namespace Flensrocker.Identity.Abstractions;

public static class IdentityConstants
{
  public const string Module = "Identity";

  public static class UserEvent
  {
    public const string Base = $"{Module}_UserEvent";
    public const string Confirmed = $"{Base}_Confirmed";
    public const string Registered = $"{Base}_Registered";
  }
}
