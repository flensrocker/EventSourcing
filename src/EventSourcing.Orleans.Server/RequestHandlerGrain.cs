using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Orleans.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Flensrocker.EventSourcing.Orleans.Server;

public abstract class RequestHandlerGrain<TRequest, TResponse> : Grain, IRequestHandlerGrain<TRequest, TResponse>
{
  public async Task<DomainResult<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken)
  {
    await using var requestScope = ServiceProvider.CreateAsyncScope();
    var requestHandler = requestScope.ServiceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
    return await requestHandler.HandleAsync(request, cancellationToken);
  }
}

public abstract class RequestHandlerGrainWithGuidKey<TRequest, TResponse>
  : RequestHandlerGrain<TRequest, TResponse>,
    IRequestHandlerGrainWithGuidKey<TRequest, TResponse> { }

public abstract class RequestHandlerGrainWithStringKey<TRequest, TResponse>
  : RequestHandlerGrain<TRequest, TResponse>,
    IRequestHandlerGrainWithStringKey<TRequest, TResponse> { }
