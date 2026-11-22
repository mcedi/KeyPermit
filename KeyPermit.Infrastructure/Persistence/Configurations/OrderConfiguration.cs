using KeyPermit.Domain.Entities;
using KeyPermit.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KeyPermit.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.TotalPrice)
            .HasPrecision(18, 2);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsMany(o => o.Items, items =>
        {
            items.ToTable("OrderItems");

            items.WithOwner().HasForeignKey("OrderId");

            items.HasKey("OrderId", nameof(OrderItem.KeyId));

            items.Property(i => i.Price)
                .HasPrecision(18, 2);

            items.HasOne(i => i.Key)
                .WithMany()
                .HasForeignKey(i => i.KeyId)
                .OnDelete(DeleteBehavior.Restrict);

            items.HasIndex(i => i.KeyId)
                .IsUnique();
        });

        builder.Navigation(o => o.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}