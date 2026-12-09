using Microsoft.AspNetCore.Components.Authorization;

namespace SmtOrders.Web.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers one typed HttpClient per API resource, all pointing at the same base address and sending the login token.</summary>
    public static IServiceCollection AddApiClients(this IServiceCollection services, Uri baseAddress)
    {
        services.AddSingleton<TokenStore>();
        services.AddTransient<AuthHeaderHandler>();
        services.AddAuthorizationCore();
        services.AddCascadingAuthenticationState();
        services.AddScoped<AuthenticationStateProvider, TokenAuthStateProvider>();

        services.AddHttpClient<AuthApiClient>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<OrdersApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthHeaderHandler>();
        services.AddHttpClient<BoardsApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthHeaderHandler>();
        services.AddHttpClient<ComponentsApiClient>(c => c.BaseAddress = baseAddress).AddHttpMessageHandler<AuthHeaderHandler>();
        return services;
    }
}
