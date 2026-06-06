using MediatR;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.DTOs.Orders;

namespace RestaurantManagementSystem.Application.Features.MenuItems.Queries.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderService _orderService;

        public GetOrderByIdQueryHandler(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<OrderDto> Handle(
            GetOrderByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _orderService.GetByIdAsync(request.Id, cancellationToken);
        }
    }
}
