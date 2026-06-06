using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Abstractions.Persistence
{
    public interface IMenuItemRepository : IGenericRepository<MenuItem>
    {
        Task<MenuItem?> GetMenuItemWithCategoryAsync(
            int menuItemId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItem>> GetMenuItemsWithCategoryAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItem>> GetAvailableMenuItemsAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItem>> GetMenuItemsByCategoryIdAsync(
            int categoryId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItem>> GetPagedAsync(
            MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken = default);

        Task<int> GetCountAsync(
            MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken = default);
    }
}
