using Microsoft.EntityFrameworkCore;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Domain.Common;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity
    {
        protected readonly AppDbContext DbContext;

        public GenericRepository(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public async Task<TEntity?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await DbContext.Set<TEntity>()
                .FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await DbContext.Set<TEntity>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await DbContext.Set<TEntity>()
                .AddAsync(entity, cancellationToken);
        }

        public void Update(TEntity entity)
        {
            DbContext.Set<TEntity>().Update(entity);
        }

        public void Delete(TEntity entity)
        {
            DbContext.Set<TEntity>().Remove(entity);
        }
    }
}
