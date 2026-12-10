using Flensrocker.EventSourcing.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.EventSourcing.Orleans.Abstractions;

public static class OrleansDomainEventExtensions
{
  extension(IServiceCollection services)
  {
    public IServiceCollection AddOrleansDomainEventStreamPublisher()
    {
      services.AddDomainEventPublisher<OrleansDomainEventStreamPublisher>();
      services.AddSingleton<ILifecycleParticipant<IClusterClientLifecycle>>(sp =>
        sp.GetRequiredService<OrleansDomainEventStreamPublisher>()
      );
      services.AddSingleton<ILifecycleParticipant<ISiloLifecycle>>(sp => sp.GetRequiredService<OrleansDomainEventStreamPublisher>());

      return services;
    }

    public IServiceCollection AddCommandHandlerGrain<TCommandBase>()
    {
      services.AddKeyedScoped<ICommandHandler<TCommandBase>>(KeyedService.AnyKey, (sp, key) =>
      {
        if (key is not Guid id)
          throw new ArgumentException("Key must be Guid");

        var client = sp.GetRequiredService<IClusterClient>();
        return client.GetGrain<ICommandHandlerGrain<TCommandBase>>(id);
      });

      return services;
    }

    public IServiceCollection AddRequestHandlerGrain<TGrain, TRequest, TResponse>()
      where TGrain : IRequestHandlerGrain<TRequest, TResponse>
    {
      services.AddKeyedScoped<IRequestHandler<TRequest, TResponse>>(KeyedService.AnyKey, (sp, key) =>
      {
        if (typeof(IRequestHandlerGrainWithGuidKey<TRequest, TResponse>).IsAssignableFrom(typeof(TGrain)))
        {
          if (key is not Guid gId)
            throw new ArgumentException("Key must be Guid");

          var client = sp.GetRequiredService<IClusterClient>();
          return client.GetGrain<IRequestHandlerGrainWithGuidKey<TRequest, TResponse>>(gId);
        }

        if (typeof(IRequestHandlerGrainWithStringKey<TRequest, TResponse>).IsAssignableFrom(typeof(TGrain)))
        {
          if (key is not string sId)
            throw new ArgumentException("Key must be string");

          var client = sp.GetRequiredService<IClusterClient>();
          return client.GetGrain<IRequestHandlerGrainWithStringKey<TRequest, TResponse>>(sId);
        }

        throw new ArgumentException("Key must be Guid or string");
      });

      return services;
    }

    public IServiceCollection AddMappingGrain<TGrain>()
      where TGrain : class, IGrainWithStringKey
    {
      services.AddKeyedScoped(KeyedService.AnyKey, (sp, key) =>
      {
        if (key is not string mappingId)
          throw new ArgumentException("Key must be string");

        var client = sp.GetRequiredService<IClusterClient>();
        return client.GetGrain<TGrain>(mappingId);
      });

      return services;
    }

    public IServiceCollection AddProjectionGrain<TProjection>()
    {
      services.AddKeyedScoped<IDomainEventProjection<TProjection>>(KeyedService.AnyKey, (sp, key) =>
      {
        if (key is not Guid id)
          throw new ArgumentException("Key must be Guid");

        var client = sp.GetRequiredService<IClusterClient>();
        return client.GetGrain<IDomainEventProjectionGrain<TProjection>>(id);
      });

      return services;
    }
  }
}
