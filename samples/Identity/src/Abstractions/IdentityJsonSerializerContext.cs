using System.Text.Json.Serialization;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Abstractions;

[JsonSerializable(typeof(UserCommand))]
[JsonSerializable(typeof(UserEvent))]
[JsonSerializable(typeof(AuthRequest.SignIn), TypeInfoPropertyName = AuthConstants.AuthRequest.SignIn)]
[JsonSerializable(typeof(AuthRequest.SignUp), TypeInfoPropertyName = AuthConstants.AuthRequest.SignUp)]
[JsonSerializable(typeof(AuthResponse.SignIn), TypeInfoPropertyName = AuthConstants.AuthResponse.SignIn)]
[JsonSerializable(typeof(AuthResponse.SignUp), TypeInfoPropertyName = AuthConstants.AuthResponse.SignUp)]
[JsonSerializable(typeof(UserView.Auth))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
public partial class IdentityJsonSerializerContext : JsonSerializerContext { }
