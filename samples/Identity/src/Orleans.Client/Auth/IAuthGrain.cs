using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Orleans.Client.Auth;

// Grain-Key: normalized email address
public interface IAuthGrain : IAuthHandler, IGrainWithStringKey { }
