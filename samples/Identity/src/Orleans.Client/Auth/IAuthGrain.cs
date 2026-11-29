using Flensrocker.Identity.Abstractions.Auth;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// Grain-Key: normalized email address
public interface IAuthGrain : IAuthHandler, IGrainWithStringKey { }
