using MediatR;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.DTOs.Orders;

namespace RestaurantManagementSystem.Application.Features.MenuItems.Queries.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderService _orderService;

        public CreateOrderCommandHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken) => 
            await _orderService.CreateAsync(request.Request, request.CustomerId,request.CustomerName, cancellationToken);
    }
}
