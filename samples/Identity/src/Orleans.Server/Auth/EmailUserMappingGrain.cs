using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

public class EmailUserMappingGrain(IDomainEventStore<UserEvent> eventStore) : Grain, IEmailUserMappingGrain
{
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  public async Task<DomainResult<EmailUserResponse.KnockOn>> KnockOn(EmailUserRequest.KnockOn request, CancellationToken cancellationToken)
  {
    var normalizedEmail = this.GetPrimaryKeyString();
    var isRegistered = false;
    string[] authMethods = [IdentityConstants.AuthMethodPassword];

    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
    if (!userId.HasValue)
    {
      userId = Guid.CreateVersion7();

      if (!await _eventStore.StoreMapping(normalizedEmail, null, userId.Value, cancellationToken))
        return new DomainResult.InternalError("Something went wrong!");
    }
    else
    {
      var knockOnView = await _eventStore.ReadStateFromStorage<UserView.KnockOn>(userId.Value, cancellationToken);

      isRegistered = knockOnView.Value.IsRegistered;
      if (knockOnView.Value.ConfirmedEmails.Count > 0)
        authMethods = [.. authMethods, IdentityConstants.AuthMethodEmailCode];
    }

    return new EmailUserResponse.KnockOn
    {
      UserId = userId.Value,
      IsRegistered = isRegistered,
      AuthMethods = authMethods,
    };
  }

  public async Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken)
  {
    return new DomainResult.InternalError("Not Implemented");
  }

  public async Task SignOut(CancellationToken cancellationToken) { }

  public async Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken)
  {
    return new DomainResult.InternalError("Not Implemented");
  }
}
