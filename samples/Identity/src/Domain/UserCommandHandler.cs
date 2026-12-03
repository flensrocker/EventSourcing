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
        UserCommand.Confirm cmd => Task.FromResult(Confirm(state, cmd)),
        UserCommand.Register cmd => Register(state, cmd),
        _ => Task.FromResult<DomainResult<UserEvent[]>>(
          new DomainResult<UserEvent[]>.InternalError { Message = $"Unhandled conmmand {command?.GetType().FullName}" }
        ),
      }
    ).ConfigureAwait(false);
  }

  private static DomainResult<UserEvent[]> Confirm(UserCommandState state, UserCommand.Confirm command)
  {
    return command switch
    {
      _ when state.Version == 0 => new DomainResult.NotFound("The user does not exist."),
      _ when state.ConfirmedEmails.Contains(command.Email) => (UserEvent[])[],
      _ => (UserEvent[])[new UserEvent.Confirmed { Email = command.Email }],
    };
  }

  private async Task<DomainResult<UserEvent[]>> Register(UserCommandState state, UserCommand.Register command)
  {
    if (state.Version > 0)
      return new DomainResult.BadRequest("The user is already registered.");

    return await _serviceProvider
      .GetAuthMethod(command.AuthMethodName)
      .Pipe(async authMethod =>
        await authMethod
          .HashSecret(state, command.Secret, default)
          .Pipe<string, UserEvent[]>(hashedSecret =>
            (UserEvent[])
              [
                new UserEvent.Registered
                {
                  DisplayName = command.DisplayName,
                  Email = command.Email,
                  AuthMethodName = command.AuthMethodName,
                  HashedSecret = hashedSecret,
                },
              ]
          )
          .ConfigureAwait(false)
      )
      .ConfigureAwait(false);
  }
}
