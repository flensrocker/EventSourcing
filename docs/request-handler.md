# Request Handler

A request-handler is an object that receives a request, processes it and returns a response.
It implements the interface `IRequestHandler<TRequest, TResponse>`.
It is registered as a scoped service in the dependency injection container.
You can use the `HandleRequestAsync<TRequest, TResponse>(request, cancellationToken)` extension method on the `IServiceProvider` for calling it.
While it can be used directly, calls to the request-handler can be tunneled throught a request-handler-grain to avoid race conditions.

A request-handler-grain wraps the interface in a `IRequestHandlerGrainWithGuidKey` or `IRequestHandlerGrainWithStringKey` depending on the type of your concurrency token.
All requests with the same id are forwarded to the same grain, so they are handled one after the other.
With this in place you can avoid handling race conditions inside your domain logic.
The grain interfaces are registered as keyed services in the dependency injection container so they can request the non-keyed (domain) request-handler in the scope of the grain call.
You can use the `HandleRequestAsync<TRequest, TResponse>(id, request, cancellationToken)` extension method on the `IServiceProvider` for this.

If you have different kinds of request/reponse pairs that should be queued like this, they must derive from a common base class (separately for the request and response type).
The request-handler can then be registered in DI on the base classes.
