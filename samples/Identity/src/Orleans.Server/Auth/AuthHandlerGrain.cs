using Flensrocker.EventSourcing.Orleans.Server;
using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Orleans.Server.Auth;

// Grain-Key: normalized username
public class AuthHandlerGrain : RequestHandlerGrainWithStringKey<AuthRequest, AuthResponse> { }
