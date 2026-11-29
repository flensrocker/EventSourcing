using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Orleans.Client.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

public class EmailUserMappingGrain(IDomainEventStore<UserEvent> eventStore) : Grain, IEmailUserMappingGrain
{
  private readonly IDomainEventStore<UserEvent> _eventStore = eventStore;

  public async Task<DomainResult<EmailUserResponse.KnockOn>> KnockOn(EmailUserRequest.KnockOn request)
  {
    return new DomainResult.InternalError("Not Implemented");
  }

  public async Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request)
  {
    return new DomainResult.InternalError("Not Implemented");
  }

  public async Task SignOut() { }

  public async Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request)
  {
    return new DomainResult.InternalError("Not Implemented");
  }
}
