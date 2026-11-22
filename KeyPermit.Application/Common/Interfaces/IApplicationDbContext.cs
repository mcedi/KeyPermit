using KeyPermit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<KeyCategory> KeyCategories { get; }
    DbSet<KeyType> KeyTypes { get; }
    DbSet<KeyPublisher> KeyPublishers { get; }
    DbSet<Key> Keys { get; }
    DbSet<Order> Orders { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}