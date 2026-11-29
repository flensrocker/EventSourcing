using Microsoft.AspNetCore.Authentication.Cookies;

namespace Flensrocker.Identity.WebApi;

public static class IdentityWebApiConstants
{
  public const string AuthenticationScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}
