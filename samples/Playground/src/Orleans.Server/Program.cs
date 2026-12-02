using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Orleans.Abstractions;
using Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;
using Flensrocker.EventSourcing.Persistence.PostgreSQL;
using Flensrocker.Identity.Abstractions;
using Flensrocker.Identity.Domain;
using Flensrocker.Identity.Orleans.Server;
using Flensrocker.Identity.Persistence.PostgreSQL;
using Flensrocker.Measure.Orleans.Abstractions;
using Flensrocker.Measure.Orleans.Server;
using Flensrocker.ToDo.Abstractions;
using Flensrocker.ToDo.Domain;
using Flensrocker.ToDo.Orleans.Server;
using Flensrocker.ToDo.Persistence.PostgreSQL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NATS.Client.Core;
using Orleans.Streaming.NATS.Hosting;
using Playground.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

var globalJsonOptions = new EventSourcingJsonSerializerOptions().AddIdentityJsonOptions().AddMeasureJsonOptions().AddToDoJsonOptions();

builder.AddKeyedRedisClient(ServiceKeys.OrleansClustering);

builder.Services.AddFlensrockerEventSourcingCore(globalJsonOptions);
builder
  .Services.AddPostgreSQLDomainEventStore(() => new EntityFrameworkCoreDomainEventStoreOptions { ConnectionName = ServiceKeys.PostgresDb })
  .ForIdentityEvents()
  .ForToDoEvents();

builder.Services.AddIdentity().AddIdentityAuthMethods();

builder
  .Services.AddToDo()
  .AddToDoPostgreSQLPersistence(() => new ToDoPostgreSQLPersistenceOptions { ConnectionName = ServiceKeys.PostgresDb });

builder.UseOrleans(siloBuilder =>
{
  siloBuilder.AddCustomStorageBasedLogConsistencyProvider(OrleansConstants.LogStorageProviderName);

  var natsConnectionString = builder.Configuration.GetConnectionString(ServiceKeys.OrleansStreaming)
    ?? throw new InvalidOperationException("NATS connection string not configured.");
  siloBuilder.AddNatsStreams(OrleansConstants.DomainEventStreamProviderName, options =>
  {
    options.StreamName = OrleansConstants.DomainEventStreamProviderName;
    options.JsonSerializerOptions = globalJsonOptions.Options;
    options.NatsClientOptions = NatsOpts.Default with { Url = natsConnectionString };
  });

  siloBuilder.AddIdentityOrleans();
  siloBuilder.AddMeasureOrleans();
  siloBuilder.AddToDoOrleans();
});

await builder.Build().RunAsync();
