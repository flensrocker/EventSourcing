using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain.Auth;

public class AuthHandler(IServiceProvider serviceProvider, IDomainEventStore<UserEvent> eventStore) : IAuthHandler
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  public async Task<DomainResult<AuthResponse.SignIn>> SignIn(AuthRequest.SignIn request, CancellationToken cancellationToken)
  {
    var normalizedEmail = request.NormalizedEmail;

    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
    if (!userId.HasValue)
      return new DomainResult.BadRequest("Signing in with this email is not possible.");

    var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);

    return await _serviceProvider
      .GetAuthMethod(request.AuthMethod)
      .Pipe(async authMethod =>
        authView.AuthMethodNameHashedSecretMap.TryGetValue(request.AuthMethod, out var hashedSecret)
          ? await authMethod.VerifySecret(authView, hashedSecret, request.Secret, cancellationToken).ConfigureAwait(false)
          : new DomainResult.BadRequest("Signing in with this email is not possible.")
      )
      .Pipe(_ => DomainResult.Success(new AuthResponse.SignIn { User = authView.ToUser() }))
      .ConfigureAwait(false);
  }

  public async Task<DomainResult<AuthResponse.SignUp>> SignUp(AuthRequest.SignUp request, CancellationToken cancellationToken)
  {
    var normalizedEmail = request.NormalizedEmail;

    return await UserCommand
      .Register.Create(displayName: request.DisplayName, email: request.Email, authMethodName: request.AuthMethod, secret: request.Secret)
      .Pipe(async registerCommand =>
      {
        var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken);
        if (userId.HasValue)
        {
          var (_, signUpView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);
          if (signUpView.Version > 0)
            return new DomainResult.BadRequest("Signing up with this email is not possible.");
        }
        else
        {
          userId = Guid.CreateVersion7();
          if (!await _eventStore.StoreMapping(normalizedEmail, null, userId.Value, cancellationToken))
            return new DomainResult.InternalError("Something went wrong!");
        }

        var registerResult = await _serviceProvider.ExecuteCommandAsync<UserCommand>(userId.Value, registerCommand);
        if (!registerResult.IsSuccess())
          await _eventStore.ClearMapping(normalizedEmail, null, cancellationToken);

        return await registerResult.Pipe(async _ =>
        {
          var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken);

          return DomainResult.Success(new AuthResponse.SignUp { User = authView.ToUser() });
        });
      });
  }
}
