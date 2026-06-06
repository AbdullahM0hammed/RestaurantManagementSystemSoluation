using RestaurantManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }

        public string CustomerId { get; set; } = null!;

        public string CustomerName { get; set; } = null!;

        public string? CustomerPhone { get; set; }

        public string? DeliveryAddress { get; set; }

        public DateTime OrderDateUtc { get; set; }

        public OrderStatus Status { get; set; }

        public decimal TotalAmount { get; set; }

        public IReadOnlyList<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
