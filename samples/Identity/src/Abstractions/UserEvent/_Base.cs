namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.UserEvent.Base)]
public abstract partial record UserEvent
{
  private UserEvent() { }
}
