using System.Runtime.CompilerServices;
using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Extensions.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;

internal partial class EntityFrameworkCoreDomainEventStore<TEventBase, TDbContext>(
  EventSourcingJsonSerializerOptions jsonOptions,
  IDomainEventStoreDbProvider dbProvider,
  IDbContextFactory<TDbContext> dbContextFactory,
  IEnumerable<IDbStrongConsistentProjection<TEventBase, TDbContext>> strongConsistentProjections,
  ILogger<EntityFrameworkCoreDomainEventStore<TEventBase, TDbContext>> logger
) : IDomainEventStore<TEventBase>
  where TEventBase : class
  where TDbContext : DbContext
{
  private readonly EventSourcingJsonSerializerOptions _jsonOptions = jsonOptions;
  private readonly IDomainEventStoreDbProvider _dbProvider = dbProvider;
  private readonly IDbContextFactory<TDbContext> _dbContextFactory = dbContextFactory;
  private readonly IEnumerable<IDbStrongConsistentProjection<TEventBase, TDbContext>> _strongConsistentProjections =
    strongConsistentProjections;
  private readonly ILogger<EntityFrameworkCoreDomainEventStore<TEventBase, TDbContext>> _logger = logger;

  public string StreamType { get; } = jsonOptions.GetTypeName(typeof(TEventBase));

  async Task<KeyValuePair<int, TState>> IDomainEventStore<TEventBase>.ReadStateFromStorage<TState>(
    Guid streamId,
    CancellationToken cancellationToken
  )
  {
    var state = new TState();

    await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

    var domainEventList = await dbContext
      .Set<MessageEntity>()
      .AsNoTracking()
      .Where(e => e.StreamType == StreamType && e.StreamId == streamId && e.StreamVersion > 0)
      .OrderBy(e => e.StreamVersion)
      .Select(e => e.ToDomainEvent<TEventBase>(_jsonOptions.Options))
      .ToArrayAsync(cancellationToken)
      .ConfigureAwait(false);

    if (domainEventList is { Length: > 0 })
    {
      state.ApplyEvents(domainEventList);

      return new KeyValuePair<int, TState>(domainEventList[domainEventList.Length - 1].Metadata.StreamVersion, state);
    }

    return new KeyValuePair<int, TState>(0, state);
  }

  async Task<bool> IDomainEventStore<TEventBase>.ApplyUpdatesToStorage(
    Guid streamId,
    IReadOnlyList<DomainEvent> updates,
    int expectedVersion
  )
  {
    if (updates.Count == 0)
      return true;

    try
    {
      var insertSql = _dbProvider.GenerateInsertSql(updates, _jsonOptions.Options);

      await using var strategyDbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);

      return await strategyDbContext
        .Database.CreateExecutionStrategy()
        .ExecuteAsync(async () =>
        {
          await using var dbContext = await _dbContextFactory.CreateDbContextAsync().ConfigureAwait(false);
          await using var transaction = await dbContext.Database.BeginTransactionAsync().ConfigureAwait(false);

          var insertedCount = await dbContext
            .Database.ExecuteSqlRawAsync(insertSql.InsertScript, insertSql.Parameters)
            .ConfigureAwait(false);

          if (insertedCount != updates.Count)
          {
            await transaction.RollbackAsync().ConfigureAwait(false);
            LogInsertCountError(_logger, StreamType, streamId, expectedVersion, insertedCount, updates.Count);

            return false;
          }

          foreach (var strongConsistentProjection in _strongConsistentProjections)
          {
            await strongConsistentProjection.ApplyEvents(this, dbContext, updates).ConfigureAwait(false);
          }

          await transaction.CommitAsync().ConfigureAwait(false);
          return true;
        })
        .ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      LogInsertError(_logger, ex, StreamType, streamId, expectedVersion);

      return false;
    }
  }

  async Task<IReadOnlyList<DomainEvent>?> IDomainEventStore<TEventBase>.ReadEventsFromStorage(
    Guid streamId,
    int fromVersionIncl,
    int toVersionExcl,
    CancellationToken cancellationToken
  )
  {
    if (fromVersionIncl > 0 && (toVersionExcl <= 0 || toVersionExcl > fromVersionIncl))
    {
      await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

      var domainEventList = await dbContext
        .Set<MessageEntity>()
        .AsNoTracking()
        .Where(e =>
          e.StreamType == StreamType
          && e.StreamId == streamId
          && e.StreamVersion >= fromVersionIncl
          && (toVersionExcl <= 0 || e.StreamVersion < toVersionExcl)
        )
        .OrderBy(e => e.StreamVersion)
        .Select(e => e.ToDomainEvent<TEventBase>(_jsonOptions.Options))
        .ToArrayAsync(cancellationToken)
        .ConfigureAwait(false);

      if (
        domainEventList is { Length: > 0 }
        && domainEventList[0].Metadata.StreamVersion == fromVersionIncl
        && (toVersionExcl <= 0 || domainEventList[^1].Metadata.StreamVersion == toVersionExcl - 1)
      )
      {
        return domainEventList;
      }
    }

    return null;
  }

  async IAsyncEnumerable<DomainEvent> IDomainEventStore<TEventBase>.ReadAllEventsFromStorage(
    [EnumeratorCancellation] CancellationToken cancellationToken
  )
  {
    await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

    var domainEventList = dbContext
      .Set<MessageEntity>()
      .AsNoTracking()
      .Where(e => e.StreamType == StreamType)
      .OrderBy(e => e.GlobalIndex)
      .Select(e => e.ToDomainEvent<TEventBase>(_jsonOptions.Options))
      .AsAsyncEnumerable();

    await foreach (var domainEvent in domainEventList.WithCancellation(cancellationToken).ConfigureAwait(false))
      yield return domainEvent;
  }

  async Task<bool> IDomainEventStore<TEventBase>.StoreMapping(
    string mappingId,
    Guid? tenantId,
    Guid streamId,
    CancellationToken cancellationToken
  )
  {
    try
    {
      await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

      var mapping = new MappingEntity
      {
        MappingId = mappingId,
        TenantId = MappingExtensions.MapGuidToString(tenantId),
        StreamType = StreamType,
        StreamId = streamId,
      };
      await dbContext.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
      await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

      return true;
    }
    catch (Exception ex)
    {
      LogStoreMappingError(_logger, ex, mappingId, StreamType, streamId);

      if (ex is DbUpdateException)
        return false;
      else
        throw;
    }
  }

  async Task<Guid?> IDomainEventStore<TEventBase>.ReadMapping(string mappingId, Guid? tenantId, CancellationToken cancellationToken)
  {
    await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

    var dbTenantId = MappingExtensions.MapGuidToString(tenantId);
    var streamId = await dbContext
      .Set<MappingEntity>()
      .AsNoTracking()
      .Where(m => m.MappingId == mappingId && m.TenantId == dbTenantId && m.StreamType == StreamType)
      .Select(m => (Guid?)m.StreamId)
      .FirstOrDefaultAsync(cancellationToken)
      .ConfigureAwait(false);

    return streamId;
  }

  async Task IDomainEventStore<TEventBase>.ClearMapping(string mappingId, Guid? tenantId, CancellationToken cancellationToken)
  {
    await using var dbContext = await _dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

    var dbTenantId = MappingExtensions.MapGuidToString(tenantId);
    await dbContext
      .Set<MappingEntity>()
      .Where(m => m.MappingId == mappingId && m.TenantId == dbTenantId && m.StreamType == StreamType)
      .ExecuteDeleteAsync(cancellationToken)
      .ConfigureAwait(false);
  }

  [LoggerMessage(
    LogLevel.Error,
    Message = "Failure in applying updates to storage for events of type {StreamType}, stream-id {StreamId} and expected version {ExpectedVersion}: insert only {InsertedCount} instead of {ExpectedCount}"
  )]
  internal static partial void LogInsertCountError(
    ILogger logger,
    string streamType,
    Guid streamId,
    int expectedVersion,
    int insertedCount,
    int expectedCount
  );

  [LoggerMessage(LogLevel.Error, Message = "Failure in applying strong consistent projection of type {ProjectionType}")]
  internal static partial void LogProjectionUpdateError(ILogger logger, Exception ex, Type projectionType);

  [LoggerMessage(
    LogLevel.Error,
    Message = "Failure in applying updates to storage for events of type {StreamType}, stream-id {StreamId} and expected version {ExpectedVersion}"
  )]
  internal static partial void LogInsertError(ILogger logger, Exception ex, string streamType, Guid streamId, int expectedVersion);

  [LoggerMessage(LogLevel.Error, Message = "Failure in storing the mapping of {StringId} for type {StreamType} and stream-id {StreamId}")]
  internal static partial void LogStoreMappingError(ILogger logger, Exception ex, string stringId, string streamType, Guid streamId);
}
