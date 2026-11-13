using KeyPermit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KeyPermit.Infrastructure.Persistence.Configurations;

public sealed class KeyConfiguration : IEntityTypeConfiguration<Key>
{
    public void Configure(EntityTypeBuilder<Key> builder)
    {
        builder.ToTable("Keys");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(k => k.Description)
            .HasMaxLength(1000);

        builder.Property(k => k.ImageUrl)
            .HasMaxLength(500);

        builder.Property(k => k.Price)
            .HasPrecision(18, 2);

        builder.Property(k => k.ActivationCode)
            .IsRequired()
            .HasMaxLength(100);

        // The same activation code must never be sold twice
        builder.HasIndex(k => k.ActivationCode)
            .IsUnique();

        // Computed from OwnerId, not a column
        builder.Ignore(k => k.IsSold);

        // Foreign keys; Restrict = a category/type/publisher with keys cannot be hard-deleted
        builder.HasOne(k => k.KeyCategory)
            .WithMany()
            .HasForeignKey(k => k.KeyCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.KeyType)
            .WithMany()
            .HasForeignKey(k => k.KeyTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.KeyPublisher)
            .WithMany()
            .HasForeignKey(k => k.KeyPublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        // Concurrency token: prevents two customers buying the same key at the same time
        builder.Property<byte[]>("RowVersion")
            .IsRowVersion();
    }
}