using KeyPermit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<KeyCategory> KeyCategories { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}