using AutoMapper;
using FluentValidation;
using RestaurantManagementSystem.Application.Abstractions.Persistence;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Common.Exceptions;
using RestaurantManagementSystem.Application.Common.Pagination;
using RestaurantManagementSystem.Application.Common.Validation;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Domain.Entities;

namespace RestaurantManagementSystem.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IValidator<CreateMenuItemRequest> _createMenuItemValidator;
        private readonly IValidator<UpdateMenuItemRequest> _updateMenuItemValidator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MenuItemService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateMenuItemRequest> createMenuItemValidator, IValidator<UpdateMenuItemRequest> updateMenuItemValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createMenuItemValidator = createMenuItemValidator;
            _updateMenuItemValidator = updateMenuItemValidator;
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
            await ValidationHelper.ValidateRequestAsync(_createMenuItemValidator, request, cancellationToken);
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
            await ValidationHelper.ValidateRequestAsync(_updateMenuItemValidator, request, cancellationToken);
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
        public async Task<PagedResult<MenuItemDto>> GetPagedAsync(MenuItemQueryParameters queryParameters,CancellationToken cancellationToken = default)
                {
                    if (queryParameters.PageNumber <= 0)queryParameters.PageNumber = 1;

                    if (queryParameters.PageSize <= 0)queryParameters.PageSize = 10;

                    var menuItems = await _unitOfWork.MenuItems.GetPagedAsync(queryParameters,cancellationToken);
                    var totalCount = await _unitOfWork.MenuItems.GetCountAsync(queryParameters,cancellationToken);
                    var menuItemDtos = _mapper.Map<IReadOnlyList<MenuItemDto>>(menuItems);
                    return new PagedResult<MenuItemDto>
                    {
                        Items = menuItemDtos,
                        PageNumber = queryParameters.PageNumber,
                        PageSize = queryParameters.PageSize,
                        TotalCount = totalCount
                    };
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
