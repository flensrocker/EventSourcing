using System.Text.Json.Serialization;

namespace Flensrocker.Identity.Abstractions;

[JsonSerializable(typeof(UserCommand))]
[JsonSerializable(typeof(UserEvent))]
[JsonSerializable(typeof(EmailUserRequest.SignIn), TypeInfoPropertyName = IdentityConstants.EmailUserRequest.SignIn)]
[JsonSerializable(typeof(EmailUserRequest.SignUp), TypeInfoPropertyName = IdentityConstants.EmailUserRequest.SignUp)]
[JsonSerializable(typeof(EmailUserResponse.SignIn), TypeInfoPropertyName = IdentityConstants.EmailUserResponse.SignIn)]
[JsonSerializable(typeof(EmailUserResponse.SignUp), TypeInfoPropertyName = IdentityConstants.EmailUserResponse.SignUp)]
[JsonSerializable(typeof(UserView.Auth))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = true)]
public partial class IdentityJsonSerializerContext : JsonSerializerContext { }
