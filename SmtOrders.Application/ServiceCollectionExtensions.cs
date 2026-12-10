using Microsoft.Extensions.DependencyInjection;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Application.Services;

namespace SmtOrders.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IBoardService, BoardService>();
        services.AddScoped<IComponentService, ComponentService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
