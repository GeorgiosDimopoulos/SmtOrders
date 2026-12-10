using Microsoft.AspNetCore.Components.Authorization;
namespace SmtOrders.Web.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers authentication and one typed HttpClient per API resource, all pointing at the same base address.</summary>
    public static IServiceCollection AddApiClients(this IServiceCollection services, Uri baseAddress)
    {
        services.AddAuthorizationCore();
        services.AddScoped<JwtAuthenticationStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());
        services.AddTransient<AuthTokenHandler>();

        // Login has no token yet, so it uses a client without the token handler
        services.AddHttpClient<AuthApiClient>(c => c.BaseAddress = baseAddress);

        services.AddHttpClient<OrdersApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthTokenHandler>();
        services.AddHttpClient<BoardsApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthTokenHandler>();
        services.AddHttpClient<ComponentsApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthTokenHandler>();
        return services;
    }
}
