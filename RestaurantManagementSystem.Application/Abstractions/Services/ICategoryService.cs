using RestaurantManagementSystem.Application.DTOs.Categories;

namespace RestaurantManagementSystem.Application.Abstractions.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
