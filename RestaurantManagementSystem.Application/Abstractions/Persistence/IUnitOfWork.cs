using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        ICategoryRepository Categories { get; }

        IMenuItemRepository MenuItems { get; }

        IOrderRepository Orders { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
