using Flensrocker.EventSourcing.Persistence.EntityFrameworkCore;
using Flensrocker.Identity.Abstractions;

namespace Flensrocker.Identity.Persistence.PostgreSQL;

public static class IdentityPostgreSQLPersistenceExtensions
{
  extension(EntityFrameworkCoreDomainEventStoreBuilder builder)
  {
    public EntityFrameworkCoreDomainEventStoreBuilder ForIdentityEvents()
    {
      return builder.ForDomainEvents<UserEvent>();
    }
  }
}
