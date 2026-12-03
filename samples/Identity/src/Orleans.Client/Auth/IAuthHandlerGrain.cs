using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// Grain-Key: normalized email address
public interface IAuthHandlerGrain : IAuthHandler, IGrainWithStringKey { }
