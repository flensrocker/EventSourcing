using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// Grain-Key: normalized email address
// TODO need better name, maybe shape like ICommandHandlerGrain?
public interface IEmailUserMappingGrain : IGrainWithStringKey
{
  Task<DomainResult<EmailUserResponse.SignIn>> SignIn(EmailUserRequest.SignIn request, CancellationToken cancellationToken);
  Task<DomainResult<EmailUserResponse.SignUp>> SignUp(EmailUserRequest.SignUp request, CancellationToken cancellationToken);
}
