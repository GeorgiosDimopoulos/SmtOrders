namespace SmtOrders.Web.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers the typed clients that talk to SmtOrders.Api.</summary>
    public static IServiceCollection AddApiClients(this IServiceCollection services, Uri apiBaseAddress)
    {
        // One HttpClient for the app, pointed at the API (WebAssembly has no socket pooling to manage)
        services.AddScoped(_ => new HttpClient { BaseAddress = apiBaseAddress });
        services.AddScoped<IOrdersApiClient, OrdersApiClient>();
        services.AddScoped<IBoardsApiClient, BoardsApiClient>();
        services.AddScoped<IComponentsApiClient, ComponentsApiClient>();
        return services;
    }
}
