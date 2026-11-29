using Flensrocker.EventSourcing.Abstractions;
using Microsoft.AspNetCore.Builder;

namespace Flensrocker.EventSourcing.Extensions.AspNetCore;

public static class AspNetCoreExtensions
{
  extension(EventSourcingJsonSerializerOptions jsonOptions)
  {
    public EventSourcingJsonSerializerOptions AddAspNetCoreJsonOptions() => jsonOptions.Add(AspNetCoreJsonSerializerContext.Default);
  }

  extension(IApplicationBuilder app)
  {
    public IApplicationBuilder UseCurrentUser()
    {
      app.UseMiddleware<CurrentUserMiddleware>();

      return app;
    }
  }
}
