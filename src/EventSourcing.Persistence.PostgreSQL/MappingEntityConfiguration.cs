using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Flensrocker.EventSourcing.Persistence.PostgreSQL;

internal class MappingEntityConfiguration(bool excludeFromMigrations) : IEntityTypeConfiguration<MappingEntity>
{
  private readonly bool _excludeFromMigrations = excludeFromMigrations;

  public void Configure(EntityTypeBuilder<MappingEntity> builder)
  {
    builder.ToTable(EntityFrameworkCoreConstants.MappingTableName, EntityFrameworkCoreConstants.SchemaName, tableBuilder =>
      tableBuilder.ExcludeFromMigrations(_excludeFromMigrations)
    );

    builder.HasKey(e => new
    {
      e.MappingId,
      e.TenantId,
      e.StreamType,
    });

    builder.Property(e => e.MappingId).HasMaxLength(EventSourcingConstants.MappingIdMaxLength);
    builder.Property(e => e.TenantId).HasMaxLength(EventSourcingConstants.MappingTenantIdMaxLength);
    builder.Property(e => e.StreamType).HasMaxLength(EventSourcingConstants.StreamTypeMaxLength);
    builder.Property(e => e.StreamId);
  }
}
