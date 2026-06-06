using RestaurantManagementSystem.Application.Common.Pagination;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Abstractions.Services
{
    public interface IMenuItemService
    {
        Task<IReadOnlyList<MenuItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItemDto>> GetAvailableAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MenuItemDto>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<PagedResult<MenuItemDto>> GetPagedAsync(
            MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken = default);

        Task<MenuItemDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<MenuItemDto> CreateAsync(CreateMenuItemRequest request, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateMenuItemRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
