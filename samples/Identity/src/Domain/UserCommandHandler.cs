using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Domain;

internal sealed class UserCommandHandler : ICommandHandler<UserEvent, UserCommand, UserCommandState>
{
  Task<DomainResult<UserEvent[]>> ICommandHandler<UserEvent, UserCommand, UserCommandState>.ExecuteCommandAsync(
    UserCommandState state,
    UserCommand command
  )
  {
    return command switch
    {
      UserCommand.Confirm cmd => Confirm(state, cmd),
      UserCommand.Register cmd => Register(state, cmd),
      _ => new DomainResult.InternalError($"Unhandled conmmand {command?.GetType().FullName}"),
    };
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

  private static DomainResult<UserEvent[]> Register(UserCommandState state, UserCommand.Register command)
  {
    return command switch
    {
      _ when state.Version > 0 => new DomainResult.BadRequest("The user is already registered."),
      _ => (UserEvent[])[new UserEvent.Registered { DisplayName = command.DisplayName, Email = command.Email }],
    };
  }
}
