using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<Category?> GetCategoryWithMenuItemsAsync(
            int categoryId,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.Categories
                .Include(category => category.MenuItems)
                .AsNoTracking()
                .FirstOrDefaultAsync(category => category.Id == categoryId, cancellationToken);
        }
    }
}
