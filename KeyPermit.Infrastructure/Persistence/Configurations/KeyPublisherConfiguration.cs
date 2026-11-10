using KeyPermit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KeyPermit.Infrastructure.Persistence.Configurations;

public sealed class KeyPublisherConfiguration : IEntityTypeConfiguration<KeyPublisher>
{
    public void Configure(EntityTypeBuilder<KeyPublisher> builder)
    {
        builder.ToTable("KeyPublishers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Prevents duplicates even when two requests run at the same time
        builder.HasIndex(c => c.Name)
            .IsUnique();
    }
}