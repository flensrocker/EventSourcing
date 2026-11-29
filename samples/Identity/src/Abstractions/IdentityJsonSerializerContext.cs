using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[JsonSerializable(typeof(UserEvent))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
public partial class IdentityJsonSerializerContext : JsonSerializerContext { }
