using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Configurations
{
    public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            builder.ToTable("MenuItems");

            builder.HasKey(menuItem => menuItem.Id);

            builder.Property(menuItem => menuItem.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(menuItem => menuItem.Description)
                .HasMaxLength(1000);

            builder.Property(menuItem => menuItem.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(menuItem => menuItem.ImageUrl)
                .HasMaxLength(1000);

            builder.Property(menuItem => menuItem.IsAvailable)
                .IsRequired();
        }
    }
}
