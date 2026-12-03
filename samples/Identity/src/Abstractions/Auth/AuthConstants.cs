namespace Flensrocker.Identity.Abstractions.Auth;

public static class AuthConstants
{
  public const string Module = $"{IdentityConstants.Module}_Auth";

  public const int AuthPasswordMinLength = 10;

  public const string AuthMethodPassword = "Password";

  public static class AuthRequest
  {
    public const string Base = $"{Module}_AuthRequest";
    public const string SignIn = $"{Base}_SignIn";
    public const string SignUp = $"{Base}_SignUp";
  }

  public static class AuthResponse
  {
    public const string Base = $"{Module}_AuthResponse";
    public const string SignIn = $"{Base}_SignIn";
    public const string SignUp = $"{Base}_SignUp";
  }
}
