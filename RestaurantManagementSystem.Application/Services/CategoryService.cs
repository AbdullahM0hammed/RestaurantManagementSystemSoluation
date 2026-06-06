using AutoMapper;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Exceptions;
using RestaurantManagementSystem.Application.DTOs.Categories;
using RestaurantManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Services
{

    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _unitOfWork.Categories.GetAllAsync(cancellationToken);

            return _mapper.Map<IReadOnlyList<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), id);

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
        {
            var category = _mapper.Map<Category>(request);

            await _unitOfWork.Categories.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
        {
            if (id != request.Id)
                throw new BadRequestException("Route id does not match request id.");

            var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), id);

            _mapper.Map(request, category);

            _unitOfWork.Categories.Update(category);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), id);

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
