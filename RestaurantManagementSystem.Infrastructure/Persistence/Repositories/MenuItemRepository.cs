using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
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
    }
}
