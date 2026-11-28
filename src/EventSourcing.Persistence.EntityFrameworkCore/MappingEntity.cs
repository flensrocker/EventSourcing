namespace Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;

public class MappingEntity
{
  public required string MappingId { get; set; }

  // Actually Guid?
  // Must be part of primary key => not possible with null columns
  // Therefore stored as Guid.ToString("N")
  // Empty string => null
  public required string TenantId { get; set; }
  public required string StreamType { get; set; }
  public required Guid StreamId { get; set; }
}

public static class MappingExtensions
{
  public static string MapGuidToString(Guid? guid) => guid.HasValue ? guid.Value.ToString("N") : "";

  public static Guid? MapStringToGuid(string id) => id.Length == 32 && Guid.TryParseExact(id, "N", out var guid) ? guid : null;
}
