namespace Flensrocker.EventSourcing.Abstractions;

public interface IRequestHandler<TRequest, TResponse>
{
  Task<DomainResult<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
