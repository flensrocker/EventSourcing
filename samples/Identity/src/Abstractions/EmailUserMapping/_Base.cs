namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.EmailUserRequest.Base)]
public abstract partial record EmailUserRequest
{
  private EmailUserRequest() { }
}

[GenerateSerializer]
[Alias(IdentityConstants.EmailUserResponse.Base)]
public abstract partial record EmailUserResponse
{
  private EmailUserResponse() { }
}
