using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Domain.Enums;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(order => order.Id);

            builder.Property(order => order.CustomerId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(order => order.CustomerName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(order => order.CustomerPhone)
                .HasMaxLength(50);

            builder.Property(order => order.DeliveryAddress)
                .HasMaxLength(500);

            builder.Property(order => order.Status)
                .HasConversion(
                    status => status.ToString(),
                    value => Enum.Parse<OrderStatus>(value))
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(order => order.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasMany(order => order.OrderItems)
                .WithOne(orderItem => orderItem.Order)
                .HasForeignKey(orderItem => orderItem.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
