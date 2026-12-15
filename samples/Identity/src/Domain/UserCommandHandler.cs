using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Domain;

internal sealed class UserCommandHandler(IServiceProvider serviceProvider) : ICommandHandler<UserEvent, UserCommand, UserCommandState>
{
  private readonly IServiceProvider _serviceProvider = serviceProvider;

  async Task<DomainResult<UserEvent[]>> ICommandHandler<UserEvent, UserCommand, UserCommandState>.ExecuteCommandAsync(
    UserCommandState state,
    UserCommand command
  )
  {
    return await (
      command switch
      {
        UserCommand.Register cmd => Register(state, cmd),
        _ => Task.FromResult<DomainResult<UserEvent[]>>(
          new DomainResult<UserEvent[]>.InternalError { Message = $"Unhandled conmmand {command?.GetType().FullName}" }
        ),
      }
    ).ConfigureAwait(false);
  }

  private async Task<DomainResult<UserEvent[]>> Register(UserCommandState state, UserCommand.Register command)
  {
    if (state.Version > 0)
      return new DomainResult.BadRequest("The user is already registered.");

    return await _serviceProvider
      .GetAuthMethod(command.AuthMethodName)
      .Pipe(authMethod =>
        authMethod
          .HashSecret(state, command.Secret, default)
          .Pipe<string, UserEvent[]>(hashedSecret =>
            (UserEvent[])
              [
                new UserEvent.Registered
                {
                  Username = command.Username,
                  DisplayName = command.DisplayName,
                  AuthMethodName = command.AuthMethodName,
                  HashedSecret = hashedSecret,
                },
              ]
          )
      )
      .ConfigureAwait(false);
  }
}
