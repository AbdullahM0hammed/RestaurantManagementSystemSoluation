using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantManagementSystem.Application.Common.Security;
using RestaurantManagementSystem.Domain.Entities;
using RestaurantManagementSystem.Infrastructure.Identity;
using RestaurantManagementSystem.Infrastructure.Persistence.DbContexts;

namespace RestaurantManagementSystem.Infrastructure.Persistence.Seeding
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            await dbContext.Database.MigrateAsync();

            await SeedRolesAsync(roleManager);
            await SeedAdminUserAsync(userManager, configuration);

            await SeedCategoriesAsync(dbContext);
            await SeedMenuItemsAsync(dbContext);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
            ApplicationRoles.Admin,
            ApplicationRoles.User
        };

            foreach (var role in roles)
            {
                var exists = await roleManager.RoleExistsAsync(role);

                if (!exists)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedAdminUserAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration)
        {
            var adminEmail = configuration["AdminUser:Email"];
            var adminPassword = configuration["AdminUser:Password"];
            var adminFullName = configuration["AdminUser:FullName"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword) ||
                string.IsNullOrWhiteSpace(adminFullName))
            {
                return;
            }

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser is null)
            {
                adminUser = new ApplicationUser
                {
                    FullName = adminFullName,
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (!result.Succeeded)
                    return;
            }

            var isAdmin = await userManager.IsInRoleAsync(adminUser, ApplicationRoles.Admin);

            if (!isAdmin)
            {
                await userManager.AddToRoleAsync(adminUser, ApplicationRoles.Admin);
            }
        }

        private static async Task SeedCategoriesAsync(AppDbContext dbContext)
        {
            var categories = new List<Category>
        {
            new Category
            {
                Name = "Pizza",
                Description = "Pizza menu items"
            },
            new Category
            {
                Name = "Burger",
                Description = "Burger menu items"
            },
            new Category
            {
                Name = "Drinks",
                Description = "Cold and hot drinks"
            },
            new Category
            {
                Name = "Desserts",
                Description = "Sweet desserts"
            }
        };

            foreach (var category in categories)
            {
                var exists = await dbContext.Categories
                    .AnyAsync(x => x.Name == category.Name);

                if (!exists)
                {
                    await dbContext.Categories.AddAsync(category);
                }
            }

            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedMenuItemsAsync(AppDbContext dbContext)
        {
            var categories = await dbContext.Categories
                .ToDictionaryAsync(x => x.Name, x => x.Id);

            var menuItems = new List<MenuItem>
        {
            new MenuItem
            {
                Name = "Chicken Pizza",
                Description = "Chicken pizza with cheese",
                Price = 150,
                IsAvailable = true,
                CategoryId = categories["Pizza"]
            },
            new MenuItem
            {
                Name = "Margherita Pizza",
                Description = "Classic cheese pizza",
                Price = 120,
                IsAvailable = true,
                CategoryId = categories["Pizza"]
            },
            new MenuItem
            {
                Name = "Cheese Burger",
                Description = "Beef burger with cheese",
                Price = 130,
                IsAvailable = true,
                CategoryId = categories["Burger"]
            },
            new MenuItem
            {
                Name = "Chicken Burger",
                Description = "Chicken burger with sauce",
                Price = 110,
                IsAvailable = true,
                CategoryId = categories["Burger"]
            },
            new MenuItem
            {
                Name = "Cola",
                Description = "Cold soft drink",
                Price = 25,
                IsAvailable = true,
                CategoryId = categories["Drinks"]
            },
            new MenuItem
            {
                Name = "Orange Juice",
                Description = "Fresh orange juice",
                Price = 45,
                IsAvailable = true,
                CategoryId = categories["Drinks"]
            },
            new MenuItem
            {
                Name = "Chocolate Cake",
                Description = "Chocolate dessert",
                Price = 70,
                IsAvailable = true,
                CategoryId = categories["Desserts"]
            }
        };

            foreach (var menuItem in menuItems)
            {
                var exists = await dbContext.MenuItems
                    .AnyAsync(x => x.Name == menuItem.Name);

                if (!exists)
                {
                    await dbContext.MenuItems.AddAsync(menuItem);
                }
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
