namespace Flensrocker.Identity.Abstractions;

public static class IdentityConstants
{
  public const string Module = "Identity";

  public const int UserUsernameMaxLength = 50;
  public const int UserDisplayNameMaxLength = 100;

  public static class UserCommand
  {
    public const string Base = $"{Module}_UserCommand";
    public const string Register = $"{Base}_Register";
  }

  public static class UserEvent
  {
    public const string Base = $"{Module}_UserEvent";
    public const string Registered = $"{Base}_Registered";
  }

  public static class UserView
  {
    public const string Base = $"{Module}_UserView";
    public const string Auth = $"{Base}_Auth";
  }
}
