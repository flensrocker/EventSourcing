using System.Collections.Immutable;

namespace Flensrocker.Identity.Abstractions;

public static class IdentityConstants
{
  public const string Module = "Identity";

  public const int AuthPasswordMinLength = 10;

  // public const string AuthMethodEmailCode = "EmailCode";
  // public const string AuthMethodPasskey = "Passkey";
  public const string AuthMethodPassword = "Password";
  public static readonly ImmutableHashSet<string> AllowedAuthMethods = [AuthMethodPassword];

  public const int UserDisplayNameMaxLength = 100;

  public static class EmailUserRequest
  {
    public const string Base = $"{Module}_EmailUserRequest";
    public const string SignIn = $"{Base}_SignIn";
    public const string SignUp = $"{Base}_SignUp";
  }

  public static class EmailUserResponse
  {
    public const string Base = $"{Module}_EmailUserResponse";
    public const string SignIn = $"{Base}_SignIn";
    public const string SignUp = $"{Base}_SignUp";
  }

  public static class UserCommand
  {
    public const string Base = $"{Module}_UserCommand";
    public const string Confirm = $"{Base}_Confirm";
    public const string Register = $"{Base}_Register";
  }

  public static class UserEvent
  {
    public const string Base = $"{Module}_UserEvent";
    public const string Confirmed = $"{Base}_Confirmed";
    public const string Registered = $"{Base}_Registered";
  }

  public static class UserView
  {
    public const string Base = $"{Module}_UserView";
    public const string SignUp = $"{Base}_SignUp";
  }
}
