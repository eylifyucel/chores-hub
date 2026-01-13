using ChoresHub.Application.Interfaces;
using ChoresHub.Application.Services;
using ChoresHub.Application.Validators;
using ChoresHub.Application.MappingProfiles;

namespace ChoresHub.WebAPI.Extensions
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(UserMappingProfile).Assembly);

            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserValidators, UserValidators>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IShoppingProductService, ShoppingProductService>();

            return services;
        }
    }
}
