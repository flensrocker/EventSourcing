namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.UserView.Base)]
public abstract partial record UserView
{
  private UserView() { }
}
