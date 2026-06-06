using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;

        public UnitOfWork(AppDbContext dbContext,ICategoryRepository categoryRepository,
            IMenuItemRepository menuItemRepository,IOrderRepository orderRepository)
        {
            _dbContext = dbContext;
            Categories = categoryRepository;
            MenuItems = menuItemRepository;
            Orders = orderRepository;
        }

        public ICategoryRepository Categories { get; }

        public IMenuItemRepository MenuItems { get; }

        public IOrderRepository Orders { get; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
