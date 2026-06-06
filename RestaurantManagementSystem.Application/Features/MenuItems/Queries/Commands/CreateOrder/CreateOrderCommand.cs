using MediatR;
using RestaurantManagementSystem.Application.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Features.MenuItems.Queries.Commands.CreateOrder
{
    public record CreateOrderCommand(CreateOrderRequest Request,string CustomerId,string CustomerName) : IRequest<OrderDto>;
}
