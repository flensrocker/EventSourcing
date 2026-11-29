using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

// TODO extract logic => Domain
public class EmailUserMappingGrain(IDomainEventStore<UserEvent> eventStore) : Grain, IEmailUserMappingGrain
{
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  public async Task<DomainResult<EmailUserResponse.KnockOn>> KnockOn(EmailUserRequest.KnockOn request, CancellationToken cancellationToken)
  {
    var normalizedEmail = this.GetPrimaryKeyString();
    var isRegistered = false;
    HashSet<string> authMethods = [IdentityConstants.AuthMethodPassword];

    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
    if (userId.HasValue)
    {
      var knockOnView = await _eventStore.ReadStateFromStorage<UserView.KnockOn>(userId.Value, cancellationToken);

      isRegistered = knockOnView.Value.IsRegistered;
      // TODO when to allow EmailCode? maybe => Unregistered || EmailIsConfirmed
      // if (!isRegistered || knockOnView.Value.ConfirmedNormalizedEmails.Contains(normalizedEmail))
      //   authMethods.Add(IdentityConstants.AuthMethodEmailCode);
    }

    return new EmailUserResponse.KnockOn { IsRegistered = isRegistered, AuthMethods = authMethods.ToArray() };
  }

  public async Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken)
  {
    return new DomainResult.InternalError("Not Implemented");
  }

  public async Task SignOut(CancellationToken cancellationToken) { }

  public async Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken)
  {
    var normalizedEmail = this.GetPrimaryKeyString();

    return await UserCommand
      .Register.Create(displayName: request.DisplayName, email: request.Email)
      .Pipe(async command =>
      {
        var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
        if (userId.HasValue)
        {
          var signUpView = await _eventStore.ReadStateFromStorage<UserView.SignUp>(userId.Value, cancellationToken);
          if (signUpView.Value.Version > 0)
            return new DomainResult.BadRequest("Signing up with this email is not possible.");
        }
        else
        {
          userId = Guid.CreateVersion7();
          if (!await _eventStore.StoreMapping(normalizedEmail, null, userId.Value, cancellationToken))
            return new DomainResult.InternalError("Something went wrong!");
        }

        var commandResult = await ServiceProvider.ExecuteCommandAsync<UserCommand>(userId.Value, command);
        if (!commandResult.IsSuccess())
          await _eventStore.ClearMapping(normalizedEmail, null, cancellationToken);

        return await commandResult.Pipe(async _ =>
        {
          var signUpView = await _eventStore.ReadStateFromStorage<UserView.SignUp>(userId.Value, cancellationToken);

          return DomainResult.Success(new EmailUserResponse.SignUp { User = signUpView.Value.ToUser() });
        });
      });
  }
}
