namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.AuthRequest.Base)]
public abstract partial record AuthRequest
{
  private AuthRequest() { }
}

[GenerateSerializer]
[Alias(IdentityConstants.AuthResponse.Base)]
public abstract partial record AuthResponse
{
  private AuthResponse() { }
}
