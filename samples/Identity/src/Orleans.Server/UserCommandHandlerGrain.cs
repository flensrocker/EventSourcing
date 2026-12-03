using Flensrocker.EventSourcing.Orleans.Abstractions;
using Flensrocker.EventSourcing.Orleans.Server;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Domain;
using Orleans.EventSourcing.CustomStorage;
using Orleans.Providers;

namespace Flensrocker.Identity.Orleans.Server;

[LogConsistencyProvider(ProviderName = OrleansConstants.LogStorageProviderName)]
public class UserCommandHandlerGrain : CommandHandlerGrain<UserEvent, UserCommand, UserCommandState>
{
  public UserCommandHandlerGrain() { }
}
