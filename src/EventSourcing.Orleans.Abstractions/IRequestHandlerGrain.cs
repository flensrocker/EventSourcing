using Flensrocker.EventSourcing.Abstractions;

namespace Flensrocker.EventSourcing.Orleans.Abstractions;

public interface IRequestHandlerGrain<TRequest, TResponse> : IRequestHandler<TRequest, TResponse> { }

public interface IRequestHandlerGrainWithGuidKey<TRequest, TResponse> : IRequestHandlerGrain<TRequest, TResponse>, IGrainWithGuidKey { }

public interface IRequestHandlerGrainWithStringKey<TRequest, TResponse> : IRequestHandlerGrain<TRequest, TResponse>, IGrainWithStringKey { }
