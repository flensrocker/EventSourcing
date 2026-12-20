using System.Runtime.CompilerServices;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Orleans.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Orleans.Streams;

namespace Flensrocker.EventSourcing.Orleans.Server;

public abstract class ExplicitDomainEventProjectionGrain<TEventBase, TProjection>
  : Grain,
    IDomainEventProjectionGrain<TProjection>,
    IDisposable
  where TEventBase : class
  where TProjection : class, IDomainEventProjectable, new()
{
  private readonly IDomainEventStore<TEventBase> _eventStore;
  private readonly ILogger _logger;

  private DomainEventProjectionObserver<TEventBase, TProjection>? _projection;
  private StreamSubscriptionHandle<DomainEvent>? _subscription;

  protected ExplicitDomainEventProjectionGrain()
  {
    _eventStore = ServiceProvider.GetRequiredService<IDomainEventStore<TEventBase>>();
    _logger = ServiceProvider.GetRequiredService<ILogger<ExplicitDomainEventProjectionGrain<TEventBase, TProjection>>>();
  }

  private async Task<DomainEventProjectionObserver<TEventBase, TProjection>?> GetOrCreateProjection(CancellationToken cancellationToken)
  {
    _projection ??= await DomainEventProjectionObserver<TEventBase, TProjection>.Create(
      _eventStore,
      this.GetPrimaryKey(),
      _logger,
      cancellationToken
    );
    return _projection;
  }

  public override async Task OnActivateAsync(CancellationToken cancellationToken)
  {
    var projection = await GetOrCreateProjection(cancellationToken);

    if (projection is not null)
    {
      var streamType = _eventStore.StreamType;
      var streamKey = this.GetPrimaryKey();
      var streamProvider = this.GetStreamProvider(OrleansConstants.DomainEventStreamProviderName);
      var streamId = StreamId.Create(streamType, streamKey);
      var stream = streamProvider.GetStream<DomainEvent>(streamId);

      _subscription = await stream.SubscribeAsync(projection);
    }
  }

  public override async Task OnDeactivateAsync(DeactivationReason reason, CancellationToken cancellationToken)
  {
    if (_subscription is not null)
    {
      await _subscription.UnsubscribeAsync();
      _subscription = null;
    }

    _projection?.Dispose();
    _projection = null;
  }

  public async Task<DomainResult<TProjection>> GetProjection(CancellationToken cancellationToken)
  {
    var projection = await GetOrCreateProjection(cancellationToken);

    if (projection?.Projection is TProjection value)
      return value;

    DeactivateOnIdle();
    return new DomainResult.NotFound();
  }

  public async IAsyncEnumerable<DomainResult<TProjection>> StreamProjection([EnumeratorCancellation] CancellationToken cancellationToken)
  {
    var projection = await GetOrCreateProjection(cancellationToken);
    if (projection is null)
    {
      yield return new DomainResult.NotFound();
      DeactivateOnIdle();
    }
    else
    {
      yield return projection.Projection;

      await foreach (var value in projection.AsObservable().ToAsyncEnumerable().WithCancellation(cancellationToken))
        yield return value;
    }
  }

  public void Dispose()
  {
    Dispose(true);
    GC.SuppressFinalize(this);
  }

  private bool _disposed = false;

  protected virtual void Dispose(bool disposing)
  {
    if (_disposed)
      return;

    if (disposing)
    {
      _projection?.Dispose();
    }

    _disposed = true;
  }
}
