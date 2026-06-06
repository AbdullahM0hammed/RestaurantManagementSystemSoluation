using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.DTOs.Orders
{
    public class CreateOrderItemRequest
    {
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }
    }

}
