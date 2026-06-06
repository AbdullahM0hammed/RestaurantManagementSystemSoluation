using RestaurantManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Abstractions.Persistence
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetOrderWithItemsAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Order>> GetOrdersByCustomerIdAsync(
            string customerId,
            CancellationToken cancellationToken = default);
    }
}
