using Flensrocker.EventSourcing.Orleans.Server;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

// Grain-Key: normalized email address
public class AuthSignInHandlerGrain : RequestHandlerGrainWithStringKey<AuthRequest.SignIn, AuthResponse.SignIn> { }
