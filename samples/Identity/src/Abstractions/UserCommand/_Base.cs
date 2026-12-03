namespace Flensrocker.Identity.Abstractions;

[GenerateSerializer]
[Alias(IdentityConstants.UserCommand.Base)]
public abstract partial record UserCommand
{
  private UserCommand() { }
}
