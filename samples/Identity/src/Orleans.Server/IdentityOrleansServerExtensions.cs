namespace Flensrocker.Identity.Orleans.Server;

public static class IdentityOrleansServerExtensions
{
  extension(ISiloBuilder siloBuilder)
  {
    public ISiloBuilder AddIdentityOrleans()
    {
      return siloBuilder;
    }
  }
}
