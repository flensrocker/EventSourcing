using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

// TODO extract logic => Domain
public class EmailUserMappingGrain(IDomainEventStore<UserEvent> eventStore) : Grain, IEmailUserMappingGrain
{
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  public async Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken)
  {
    var normalizedEmail = this.GetPrimaryKeyString();
    if (normalizedEmail != request.NormalizedEmail)
      return new DomainResult.BadRequest("Something went wrong!");

    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
    if (!userId.HasValue)
      return new DomainResult.BadRequest("Signing in with this email is not possible.");

    var authView = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);
    // TODO check password etc.

    return DomainResult.Success(new EmailUserResponse.SignIn { User = authView.Value.ToUser() });
  }

  public async Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken)
  {
    var normalizedEmail = this.GetPrimaryKeyString();
    if (normalizedEmail != request.NormalizedEmail)
      return new DomainResult.BadRequest("Something went wrong!");

    return await UserCommand
      .Register.Create(displayName: request.DisplayName, email: request.Email)
      .Pipe(async command =>
      {
        var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
        if (userId.HasValue)
        {
          var signUpView = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);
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
          var authView = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);

          return DomainResult.Success(new EmailUserResponse.SignUp { User = authView.Value.ToUser() });
        });
      });
  }
}
