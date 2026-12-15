using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain.Auth;

public class AuthHandler(IServiceProvider serviceProvider, IDomainEventStore<UserEvent> eventStore)
  : IRequestHandler<AuthRequest, AuthResponse>
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  Task<DomainResult<AuthResponse>> IRequestHandler<AuthRequest, AuthResponse>.HandleAsync(
    AuthRequest request,
    CancellationToken cancellationToken
  )
  {
    return request switch
    {
      AuthRequest.SignIn signInRequest => HandleSignInAsync(signInRequest, cancellationToken),
      AuthRequest.SignUp signUpRequest => HandleSignUpAsync(signUpRequest, cancellationToken),
      _ => Task.FromResult<DomainResult<AuthResponse>>(new DomainResult.InternalError("Unknown request")),
    };
  }

  async Task<DomainResult<AuthResponse>> HandleSignInAsync(AuthRequest.SignIn request, CancellationToken cancellationToken)
  {
    return await GetUserId(request.NormalizedUsername, cancellationToken)
      .Pipe(userId => GetAuthView(userId, cancellationToken))
      .Pipe(authView =>
        _serviceProvider
          .GetAuthMethod(request.AuthMethod)
          .Pipe(authMethod =>
            GetHashedSecret(authView, request.AuthMethod)
              .Pipe(hashedSecret => authMethod.VerifySecret(authView, hashedSecret, request.Secret, cancellationToken))
          )
          .Pipe(_ => DomainResult.Success<AuthResponse>(new AuthResponse.SignIn { User = authView.ToUser() }))
      )
      .ConfigureAwait(false);
  }

  async Task<DomainResult<AuthResponse>> HandleSignUpAsync(AuthRequest.SignUp request, CancellationToken cancellationToken)
  {
    return await UserCommand
      .Register.Create(
        username: request.Username,
        displayName: request.DisplayName,
        authMethodName: request.AuthMethod,
        secret: request.Secret
      )
      .Pipe(registerCommand =>
        CreateUserIdAsync(request.NormalizedUsername, cancellationToken)
          .Pipe(async userId =>
          {
            var registerResult = await _serviceProvider.ExecuteCommandAsync<UserCommand>(userId, registerCommand).ConfigureAwait(false);
            if (!registerResult.IsSuccess())
              await _eventStore.ClearMapping(request.NormalizedUsername, null, cancellationToken).ConfigureAwait(false);

            return await registerResult
              .Pipe(async _ =>
              {
                var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId, cancellationToken).ConfigureAwait(false);

                return DomainResult.Success<AuthResponse>(new AuthResponse.SignUp { User = authView.ToUser() });
              })
              .ConfigureAwait(false);
          })
      )
      .ConfigureAwait(false);
  }

  async Task<DomainResult<Guid>> GetUserId(string normalizedUsername, CancellationToken cancellationToken)
  {
    var userId = await _eventStore.ReadMapping(normalizedUsername, null, cancellationToken).ConfigureAwait(false);
    return userId.HasValue ? userId.Value : new DomainResult.BadRequest("Signing in with this username is not possible.");
  }

  async Task<DomainResult<UserView.Auth>> GetAuthView(Guid userId, CancellationToken cancellationToken)
  {
    var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId, cancellationToken).ConfigureAwait(false);
    return authView;
  }

  static DomainResult<string> GetHashedSecret(UserView.Auth authView, string authMethod)
  {
    return authView.AuthMethodNameHashedSecretMap.TryGetValue(authMethod, out var hashedSecret)
      ? hashedSecret
      : new DomainResult.BadRequest("Signing in with this username is not possible.");
  }

  async Task<DomainResult<Guid>> CreateUserIdAsync(string normalizedUsername, CancellationToken cancellationToken)
  {
    var userId = await _eventStore.ReadMapping(normalizedUsername, null, cancellationToken).ConfigureAwait(false);

    if (userId.HasValue)
    {
      // This might be a leftover from a previous sign-up.
      // If there's no state yet, it's ok.
      var (_, authView) = await _eventStore.ReadStateFromStorage<UserView.Auth>(userId.Value, cancellationToken).ConfigureAwait(false);

      if (authView.Version > 0)
        return new DomainResult.BadRequest("Signing up with this username is not possible.");
    }
    else
    {
      userId = Guid.CreateVersion7();

      if (!await _eventStore.StoreMapping(normalizedUsername, null, userId.Value, cancellationToken).ConfigureAwait(false))
        return new DomainResult.InternalError("Something went wrong!");
    }

    return userId.Value;
  }
}
