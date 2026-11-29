using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[JsonSerializable(typeof(UserCommand))]
[JsonSerializable(typeof(UserEvent))]
[JsonSerializable(typeof(AuthRequest.SignIn), TypeInfoPropertyName = IdentityConstants.AuthRequest.SignIn)]
[JsonSerializable(typeof(AuthRequest.SignUp), TypeInfoPropertyName = IdentityConstants.AuthRequest.SignUp)]
[JsonSerializable(typeof(AuthResponse.SignIn), TypeInfoPropertyName = IdentityConstants.AuthResponse.SignIn)]
[JsonSerializable(typeof(AuthResponse.SignUp), TypeInfoPropertyName = IdentityConstants.AuthResponse.SignUp)]
[JsonSerializable(typeof(UserView.Auth))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
public partial class IdentityJsonSerializerContext : JsonSerializerContext { }
