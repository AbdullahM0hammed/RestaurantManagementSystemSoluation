using RestaurantManagementSystem.Application.DTOs.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Abstractions.Services
{
    public interface IOrderService
    {
        Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<OrderDto>> GetByCustomerIdAsync(string customerId,CancellationToken cancellationToken = default);

        Task<OrderDto> CreateAsync(CreateOrderRequest request,string customerId,string customerName,CancellationToken cancellationToken = default);

        Task UpdateStatusAsync(int id,UpdateOrderStatusRequest request,CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
