using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain.Auth;

public class AuthHandler(IServiceProvider serviceProvider, IDomainEventStore<UserEvent> eventStore) : IAuthHandler
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  async Task<DomainResult<AuthResponse.SignIn>> IAuthHandler.SignIn(AuthRequest.SignIn request, CancellationToken cancellationToken)
  {
    static DomainResult<string> GetHashedSecret(UserView.Auth authView, string authMethod)
    {
      return authView.AuthMethodNameHashedSecretMap.TryGetValue(authMethod, out var hashedSecret)
        ? hashedSecret
        : new DomainResult.BadRequest("Signing in with this email is not possible.");
    }

    var normalizedEmail = request.NormalizedEmail;

    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken).ConfigureAwait(false);
    if (!userId.HasValue)
      return new DomainResult.BadRequest("Signing in with this email is not possible.");

    var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken).ConfigureAwait(false);

    return await _serviceProvider
      .GetAuthMethod(request.AuthMethod)
      .Pipe(authMethod =>
        GetHashedSecret(authView, request.AuthMethod)
          .Pipe(hashedSecret => authMethod.VerifySecret(authView, hashedSecret, request.Secret, cancellationToken))
      )
      .Pipe(_ => DomainResult.Success(new AuthResponse.SignIn { User = authView.ToUser() }))
      .ConfigureAwait(false);
  }

  async Task<DomainResult<AuthResponse.SignUp>> IAuthHandler.SignUp(AuthRequest.SignUp request, CancellationToken cancellationToken)
  {
    var normalizedEmail = request.NormalizedEmail;

    return await UserCommand
      .Register.Create(displayName: request.DisplayName, email: request.Email, authMethodName: request.AuthMethod, secret: request.Secret)
      .Pipe(async registerCommand =>
      {
        var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken).ConfigureAwait(false);
        if (userId.HasValue)
        {
          var (_, signUpView) = await _eventStore
            .ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken)
            .ConfigureAwait(false);
          if (signUpView.Version > 0)
            return new DomainResult.BadRequest("Signing up with this email is not possible.");
        }
        else
        {
          userId = Guid.CreateVersion7();
          if (!await _eventStore.StoreMapping(normalizedEmail, null, userId.Value, cancellationToken).ConfigureAwait(false))
            return new DomainResult.InternalError("Something went wrong!");
        }

        var registerResult = await _serviceProvider.ExecuteCommandAsync<UserCommand>(userId.Value, registerCommand).ConfigureAwait(false);
        if (!registerResult.IsSuccess())
          await _eventStore.ClearMapping(normalizedEmail, null, cancellationToken).ConfigureAwait(false);

        return await registerResult
          .Pipe(async _ =>
          {
            var (_, authView) = await _eventStore
              .ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken)
              .ConfigureAwait(false);

            return DomainResult.Success(new AuthResponse.SignUp { User = authView.ToUser() });
          })
          .ConfigureAwait(false);
      });
  }
}
