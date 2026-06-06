using AutoMapper;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Exceptions;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementSystem.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MenuItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<MenuItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var menuItems = await _unitOfWork.MenuItems.GetMenuItemsWithCategoryAsync(cancellationToken);

            return _mapper.Map<IReadOnlyList<MenuItemDto>>(menuItems);
        }

        public async Task<IReadOnlyList<MenuItemDto>> GetAvailableAsync(CancellationToken cancellationToken = default)
        {
            var menuItems = await _unitOfWork.MenuItems.GetAvailableMenuItemsAsync(cancellationToken);

            return _mapper.Map<IReadOnlyList<MenuItemDto>>(menuItems);
        }

        public async Task<IReadOnlyList<MenuItemDto>> GetByCategoryIdAsync(
            int categoryId,
            CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(categoryId, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), categoryId);

            var menuItems = await _unitOfWork.MenuItems.GetMenuItemsByCategoryIdAsync(categoryId, cancellationToken);

            return _mapper.Map<IReadOnlyList<MenuItemDto>>(menuItems);
        }

        public async Task<MenuItemDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var menuItem = await _unitOfWork.MenuItems.GetMenuItemWithCategoryAsync(id, cancellationToken);

            if (menuItem is null)
                throw new NotFoundException(nameof(MenuItem), id);

            return _mapper.Map<MenuItemDto>(menuItem);
        }

        public async Task<MenuItemDto> CreateAsync(CreateMenuItemRequest request, CancellationToken cancellationToken = default)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.CategoryId);

            var menuItem = _mapper.Map<MenuItem>(request);

            await _unitOfWork.MenuItems.AddAsync(menuItem, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var createdMenuItem = await _unitOfWork.MenuItems.GetMenuItemWithCategoryAsync(menuItem.Id, cancellationToken);

            return _mapper.Map<MenuItemDto>(createdMenuItem);
        }

        public async Task UpdateAsync(int id, UpdateMenuItemRequest request, CancellationToken cancellationToken = default)
        {
            if (id != request.Id)
                throw new BadRequestException("Route id does not match request id.");

            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id, cancellationToken);

            if (menuItem is null)
                throw new NotFoundException(nameof(MenuItem), id);

            var category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, cancellationToken);

            if (category is null)
                throw new NotFoundException(nameof(Category), request.CategoryId);

            _mapper.Map(request, menuItem);

            _unitOfWork.MenuItems.Update(menuItem);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id, cancellationToken);

            if (menuItem is null)
                throw new NotFoundException(nameof(MenuItem), id);

            _unitOfWork.MenuItems.Delete(menuItem);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
