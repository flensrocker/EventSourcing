using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain.Auth;

public class AuthSignInHandler(IServiceProvider serviceProvider, IDomainEventStore<UserEvent> eventStore)
  : IRequestHandler<AuthRequest.SignIn, AuthResponse.SignIn>
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  async Task<DomainResult<AuthResponse.SignIn>> IRequestHandler<AuthRequest.SignIn, AuthResponse.SignIn>.HandleAsync(
    AuthRequest.SignIn request,
    CancellationToken cancellationToken
  )
  {
    return await GetUserId(request.NormalizedEmail, cancellationToken)
      .Pipe(userId => GetAuthView(userId, cancellationToken))
      .Pipe(authView =>
        _serviceProvider
          .GetAuthMethod(request.AuthMethod)
          .Pipe(authMethod =>
            GetHashedSecret(authView, request.AuthMethod)
              .Pipe(hashedSecret => authMethod.VerifySecret(authView, hashedSecret, request.Secret, cancellationToken))
          )
          .Pipe(_ => DomainResult.Success(new AuthResponse.SignIn { User = authView.ToUser() }))
      )
      .ConfigureAwait(false);
  }

  async Task<DomainResult<Guid>> GetUserId(string normalizedEmail, CancellationToken cancellationToken)
  {
    var userId = await _eventStore.ReadMapping(normalizedEmail, null, cancellationToken).ConfigureAwait(false);
    if (userId.HasValue)
      return userId.Value;

    return new DomainResult.BadRequest("Signing in with this email is not possible.");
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
      : new DomainResult.BadRequest("Signing in with this email is not possible.");
  }
}
