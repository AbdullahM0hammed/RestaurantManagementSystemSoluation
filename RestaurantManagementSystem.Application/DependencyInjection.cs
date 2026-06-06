using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RestaurantManagementSystem.Application.Abstractions.Services;
using RestaurantManagementSystem.Application.Services;

namespace RestaurantManagementSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection).Assembly);

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IMenuItemService, MenuItemService>();
            services.AddScoped<IOrderService, OrderService>();
            /*
             services.AddMediatR(configuration =>{
                    configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
                });
             */
            return services;
        }
    }
}
