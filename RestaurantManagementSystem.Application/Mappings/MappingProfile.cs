using AutoMapper;
using RestaurantManagementSystem.Application.DTOs.Categories;
using RestaurantManagementSystem.Application.DTOs.MenuItems;
using RestaurantManagementSystem.Application.DTOs.Orders;
using RestaurantManagementSystem.Domain.Entities;

namespace RestaurantManagementSystem.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category
            CreateMap<Category, CategoryDto>();
            CreateMap<CreateCategoryRequest, Category>();
            CreateMap<UpdateCategoryRequest, Category>();

            // MenuItem
            CreateMap<MenuItem, MenuItemDto>()
                .ForMember(
                    destination => destination.CategoryName,
                    options => options.MapFrom(source => source.Category.Name));

            CreateMap<CreateMenuItemRequest, MenuItem>();
            CreateMap<UpdateMenuItemRequest, MenuItem>();

            // Order
            CreateMap<Order, OrderDto>()
                .ForMember(
                    destination => destination.Items,
                    options => options.MapFrom(source => source.OrderItems));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(
                    destination => destination.MenuItemName,
                    options => options.MapFrom(source => source.MenuItem.Name));
        }
    }
}
