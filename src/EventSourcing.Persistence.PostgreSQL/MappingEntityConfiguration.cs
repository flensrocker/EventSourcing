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

    builder.Property(e => e.MappingId).HasMaxLength(EntityFrameworkCoreConstants.MaxLengthMappingId);
    builder.Property(e => e.TenantId).HasMaxLength(32); // Guid Format "N"
    builder.Property(e => e.StreamType).HasMaxLength(EntityFrameworkCoreConstants.MaxLengthStreamType);
    builder.Property(e => e.StreamId);
  }
}
