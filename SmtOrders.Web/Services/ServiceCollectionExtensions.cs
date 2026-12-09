namespace SmtOrders.Web.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers one typed HttpClient per API resource, all pointing at the same base address.</summary>
    public static IServiceCollection AddApiClients(this IServiceCollection services, Uri baseAddress)
    {
        services.AddHttpClient<OrdersApiClient>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<BoardsApiClient>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<ComponentsApiClient>(c => c.BaseAddress = baseAddress);
        return services;
    }
}
