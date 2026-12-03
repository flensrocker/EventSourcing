namespace Flensrocker.Identity.Abstractions.Auth;

[GenerateSerializer]
[Alias(AuthConstants.AuthRequest.Base)]
public abstract partial record AuthRequest
{
  private AuthRequest() { }
}

[GenerateSerializer]
[Alias(AuthConstants.AuthResponse.Base)]
public abstract partial record AuthResponse
{
  private AuthResponse() { }
}
