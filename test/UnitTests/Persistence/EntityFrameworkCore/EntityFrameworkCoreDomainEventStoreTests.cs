using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Abstractions.PersistentProjection;
using Flensrocker.EventSourcing.Extensions.AspNetCore;
using Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;
using Flensrocker.EventSourcing.Persistence.PostgreSQL;
using Flensrocker.EventSourcing.Test.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Flensrocker.EventSourcing.UnitTests.Persistence.EntityFrameworkCore;

[TestClass]
public class EntityFrameworkCoreDomainEventStoreTests
{
  private ServiceCollection _services = default!;
  private ServiceProvider _serviceProvider = default!;

  public required TestContext TestContext { get; set; }

  [TestInitialize]
  public async Task TestInitialize()
  {
    await TestPostgreSQLContainer.InitializeAsync(TestContext.CancellationToken).ConfigureAwait(false);

    var connectionName = "DefaultConnection";
    var connectionString = TestPostgreSQLContainer.GetConnectionString();
    var globalJsonOptions = new EventSourcingJsonSerializerOptions().AddAspNetCoreJsonOptions().AddFooJsonOptions();

    var configuration = new ConfigurationBuilder()
      .AddInMemoryCollection([new($"ConnectionStrings:{connectionName}", connectionString)])
      .Build();

    _services = new ServiceCollection();

    _services.AddSingleton<IConfiguration>(configuration);
    _services.AddLogging();
    _services.AddSingleton<FakeTimeProvider>();
    _services.AddSingleton<TimeProvider>(sp => sp.GetRequiredService<FakeTimeProvider>());

    _services
      .AddFlensrockerEventSourcingCore(globalJsonOptions)
      .AddPostgreSQLDomainEventStore(() => new EntityFrameworkCoreDomainEventStoreOptions { ConnectionName = connectionName })
      .ForFooEvents();

    _services.AddFooPostgreSQLPersistence(() => new FooPostgreSQLPersistenceOptions { ConnectionName = connectionName });

    _serviceProvider = _services.BuildServiceProvider();

    await using var setupScope = _serviceProvider.CreateAsyncScope();

    var fooDbContext = setupScope.ServiceProvider.GetRequiredService<FooDbContext>();
    await fooDbContext.Database.EnsureCreatedAsync(TestContext.CancellationToken).ConfigureAwait(false);

    var eventSourcingDbContext = setupScope.ServiceProvider.GetRequiredService<EventSourcingDbContext>();
    await eventSourcingDbContext.Database.MigrateAsync(TestContext.CancellationToken).ConfigureAwait(false);

    await setupScope.ServiceProvider.RebuildOutdatedPersistentProjectionsAsync(forceRebuild: false).ConfigureAwait(false);
  }

  [TestCleanup]
  public async Task TestCleanup()
  {
    await _serviceProvider.DisposeAsync().ConfigureAwait(false);
  }

  [TestMethod]
  public async Task GivenSameMappingThenStoreOnlyFirst()
  {
    var mappingId = Guid.CreateVersion7().ToString();
    Guid? tenantId = Guid.CreateVersion7();
    Guid fooId = Guid.CreateVersion7();

    await using (var arrangeScope = _serviceProvider.CreateAsyncScope())
    {
      var eventStore = arrangeScope.ServiceProvider.GetRequiredService<IDomainEventStore<FooEvent>>();

      var tenantIdOk = await eventStore.StoreMapping(mappingId, tenantId, fooId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.IsTrue(tenantIdOk);
    }

    await using (var actScope = _serviceProvider.CreateAsyncScope())
    {
      var eventStore = actScope.ServiceProvider.GetRequiredService<IDomainEventStore<FooEvent>>();

      var tenantIdOk = await eventStore.StoreMapping(mappingId, tenantId, fooId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.IsFalse(tenantIdOk);
    }

    await using (var assertScope = _serviceProvider.CreateAsyncScope())
    {
      var eventStore = assertScope.ServiceProvider.GetRequiredService<IDomainEventStore<FooEvent>>();
      var eventSourcingDbContext = assertScope.ServiceProvider.GetRequiredService<EventSourcingDbContext>();

      var mappingList = await eventSourcingDbContext
        .Set<MappingEntity>()
        .AsNoTracking()
        .ToArrayAsync(TestContext.CancellationToken)
        .ConfigureAwait(false);
      Assert.HasCount(1, mappingList);
      Assert.AreEqual(mappingId, mappingList[0].MappingId);
      Assert.AreEqual(tenantId, MappingExtensions.MapStringToGuid(mappingList[0].TenantId));
      Assert.AreEqual(FooConstants.EventBase, mappingList[0].StreamType);
      Assert.AreEqual(fooId, mappingList[0].StreamId);

      var actualFooId = await eventStore.ReadMapping(mappingId, tenantId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.AreEqual(fooId, actualFooId);
    }
  }

  [TestMethod]
  public async Task GivenSameMappingForDifferentTenantIdsThenStoreEachMapping()
  {
    Guid? tenantId1 = null;
    Guid? tenantId2 = Guid.CreateVersion7();
    Guid? tenantId3 = Guid.CreateVersion7();

    var mappingId = Guid.CreateVersion7().ToString();
    Guid fooId = Guid.CreateVersion7();

    await using (var arrangeScope = _serviceProvider.CreateAsyncScope())
    {
      var eventStore = arrangeScope.ServiceProvider.GetRequiredService<IDomainEventStore<FooEvent>>();

      var tenantId1Ok = await eventStore.StoreMapping(mappingId, tenantId1, fooId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.IsTrue(tenantId1Ok);

      var tenantId2Ok = await eventStore.StoreMapping(mappingId, tenantId2, fooId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.IsTrue(tenantId2Ok);

      var tenantId3Ok = await eventStore.StoreMapping(mappingId, tenantId3, fooId, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.IsTrue(tenantId3Ok);
    }

    await using (var assertScope = _serviceProvider.CreateAsyncScope())
    {
      var eventStore = assertScope.ServiceProvider.GetRequiredService<IDomainEventStore<FooEvent>>();
      var eventSourcingDbContext = assertScope.ServiceProvider.GetRequiredService<EventSourcingDbContext>();

      var mappingList = await eventSourcingDbContext
        .Set<MappingEntity>()
        .AsNoTracking()
        .ToArrayAsync(TestContext.CancellationToken)
        .ConfigureAwait(false);
      Assert.HasCount(3, mappingList);
      Assert.AreSequenceEqual([mappingId, mappingId, mappingId], mappingList.Select(m => m.MappingId), SequenceOrder.InOrder);
      Assert.AreSequenceEqual(
        [tenantId1, tenantId2, tenantId3],
        mappingList.Select(m => MappingExtensions.MapStringToGuid(m.TenantId)),
        SequenceOrder.InAnyOrder
      );
      Assert.AreSequenceEqual(
        [FooConstants.EventBase, FooConstants.EventBase, FooConstants.EventBase],
        mappingList.Select(m => m.StreamType),
        SequenceOrder.InOrder
      );
      Assert.AreSequenceEqual([fooId, fooId, fooId], mappingList.Select(m => m.StreamId), SequenceOrder.InOrder);

      var actualFooId1 = await eventStore.ReadMapping(mappingId, tenantId1, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.AreEqual(fooId, actualFooId1);

      var actualFooId2 = await eventStore.ReadMapping(mappingId, tenantId2, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.AreEqual(fooId, actualFooId2);

      var actualFooId3 = await eventStore.ReadMapping(mappingId, tenantId3, TestContext.CancellationToken).ConfigureAwait(false);
      Assert.AreEqual(fooId, actualFooId3);
    }
  }
}
