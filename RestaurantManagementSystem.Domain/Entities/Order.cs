using RestaurantManagementSystem.Domain.Common;
using RestaurantManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Domain.Entities
{
    public class Order : AuditableEntity
    {
        public string CustomerId { get; set; } = null!;

        public string CustomerName { get; set; } = null!;

        public string? CustomerPhone { get; set; }

        public string? DeliveryAddress { get; set; }

        public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
