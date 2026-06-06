using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.DTOs.Orders
{
    public class CreateOrderRequest
    {
        public string CustomerId { get; set; } = null!;

        public string CustomerName { get; set; } = null!;

        public string? CustomerPhone { get; set; }

        public string? DeliveryAddress { get; set; }

        public List<CreateOrderItemRequest> Items { get; set; } = new();
    }
}
