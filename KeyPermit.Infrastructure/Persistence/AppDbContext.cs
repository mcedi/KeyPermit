using KeyPermit.Application.Common.Interfaces;
using KeyPermit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KeyPermit.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IApplicationDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<KeyCategory> KeyCategories => Set<KeyCategory>();
    public DbSet<KeyType> KeyTypes => Set<KeyType>();
    public DbSet<KeyPublisher> KeyPublishers => Set<KeyPublisher>();
    public DbSet<Key> Keys => Set<Key>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}