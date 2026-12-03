namespace Flensrocker.Identity.Abstractions.Auth;

public interface IAuthUser
{
  Guid UserId { get; }
  // might add additional properties later
}
