using AutoMapper;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Exceptions;
using RestaurantManagementSystem.Application.DTOs.Orders;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Domain.Enums;
using FluentValidation;
using RestaurantManagementSystem.Application.Common.Validation;

namespace RestaurantManagementSystem.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IValidator<CreateOrderRequest> _createOrderValidator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateOrderRequest> createOrderValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createOrderValidator = createOrderValidator;
        }

        public async Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id, cancellationToken);

            if (order is null)
                throw new NotFoundException(nameof(Order), id);

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IReadOnlyList<OrderDto>> GetByCustomerIdAsync(string customerId,
            CancellationToken cancellationToken = default)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByCustomerIdAsync(customerId, cancellationToken);

            return _mapper.Map<IReadOnlyList<OrderDto>>(orders);
        }

        public async Task<OrderDto> CreateAsync(CreateOrderRequest request,string customerId,string customerName,
          CancellationToken cancellationToken = default)
        {
            await ValidationHelper.ValidateRequestAsync(
                _createOrderValidator,
                request,
                cancellationToken);

            var order = new Order
            {
                CustomerId = customerId,
                CustomerName = customerName,
                CustomerPhone = request.CustomerPhone,
                DeliveryAddress = request.DeliveryAddress,
                OrderDateUtc = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };

            decimal totalAmount = 0;

            foreach (var itemRequest in request.Items)
            {
                var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(
                    itemRequest.MenuItemId,
                    cancellationToken);

                if (menuItem is null)
                    throw new NotFoundException(nameof(MenuItem), itemRequest.MenuItemId);

                if (!menuItem.IsAvailable)
                    throw new BadRequestException($"Menu item '{menuItem.Name}' is not available.");

                var unitPrice = menuItem.Price;
                var totalPrice = unitPrice * itemRequest.Quantity;

                var orderItem = new OrderItem
                {
                    MenuItemId = menuItem.Id,
                    Quantity = itemRequest.Quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = totalPrice
                };

                order.OrderItems.Add(orderItem);
                totalAmount += totalPrice;
            }

            order.TotalAmount = totalAmount;

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var createdOrder = await _unitOfWork.Orders.GetOrderWithItemsAsync(
                order.Id,
                cancellationToken);

            return _mapper.Map<OrderDto>(createdOrder);
        }
        public async Task UpdateStatusAsync(int id,UpdateOrderStatusRequest request,
           CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken);

            if (order is null)
                throw new NotFoundException(nameof(Order), id);

            order.Status = request.Status;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id, cancellationToken);

            if (order is null)
                throw new NotFoundException(nameof(Order), id);

            _unitOfWork.Orders.Delete(order);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
