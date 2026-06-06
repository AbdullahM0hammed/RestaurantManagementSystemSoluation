using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Repositories
{
    public class MenuItemRepository : GenericRepository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<MenuItem?> GetMenuItemWithCategoryAsync(
            int menuItemId,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.MenuItems
                .Include(menuItem => menuItem.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(menuItem => menuItem.Id == menuItemId, cancellationToken);
        }

        public async Task<IReadOnlyList<MenuItem>> GetMenuItemsWithCategoryAsync(
            CancellationToken cancellationToken = default)
        {
            return await DbContext.MenuItems
                .Include(menuItem => menuItem.Category)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<MenuItem>> GetAvailableMenuItemsAsync(
            CancellationToken cancellationToken = default)
        {
            return await DbContext.MenuItems
                .Include(menuItem => menuItem.Category)
                .Where(menuItem => menuItem.IsAvailable)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<MenuItem>> GetMenuItemsByCategoryIdAsync(
            int categoryId,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.MenuItems
                .Include(menuItem => menuItem.Category)
                .Where(menuItem => menuItem.CategoryId == categoryId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<MenuItem>> GetPagedAsync(
            MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilters(queryParameters);

            return await query
                .OrderBy(menuItem => menuItem.Name)
                .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                .Take(queryParameters.PageSize)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> GetCountAsync(
            MenuItemQueryParameters queryParameters,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilters(queryParameters);

            return await query.CountAsync(cancellationToken);
        }

        private IQueryable<MenuItem> ApplyFilters(MenuItemQueryParameters queryParameters)
        {
            var query = DbContext.MenuItems
                .Include(menuItem => menuItem.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParameters.SearchTerm))
            {
                var searchTerm = queryParameters.SearchTerm.Trim();

                query = query.Where(menuItem =>
                    menuItem.Name.Contains(searchTerm) ||
                    (menuItem.Description != null &&
                     menuItem.Description.Contains(searchTerm)));
            }

            if (queryParameters.CategoryId.HasValue)
            {
                query = query.Where(menuItem =>
                    menuItem.CategoryId == queryParameters.CategoryId.Value);
            }

            if (queryParameters.IsAvailable.HasValue)
            {
                query = query.Where(menuItem =>
                    menuItem.IsAvailable == queryParameters.IsAvailable.Value);
            }

            return query;
        }
    }
}
