using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<Order?> GetOrderWithItemsAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.Orders
                .Include(order => order.OrderItems)
                    .ThenInclude(orderItem => orderItem.MenuItem)
                .AsNoTracking()
                .FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetOrdersByCustomerIdAsync(
            string customerId,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.Orders
                .Include(order => order.OrderItems)
                    .ThenInclude(orderItem => orderItem.MenuItem)
                .Where(order => order.CustomerId == customerId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
