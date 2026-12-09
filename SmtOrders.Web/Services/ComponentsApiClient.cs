using SmtOrders.Application.DTOs;

namespace SmtOrders.Web.Services;

public interface IComponentsApiClient
{
    Task<ComponentDto> CreateAsync(CreateComponentDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateComponentDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class ComponentsApiClient(HttpClient http) : ApiClientBase(http), IComponentsApiClient
{
    private const string BaseUri = "api/components";

    public Task<ComponentDto> CreateAsync(CreateComponentDto dto, CancellationToken ct = default) =>
        PostAsync<CreateComponentDto, ComponentDto>(BaseUri, dto, ct);

    public Task UpdateAsync(int id, UpdateComponentDto dto, CancellationToken ct = default) =>
        PutAsync($"{BaseUri}/{id}", dto, ct);

    public Task DeleteAsync(int id, CancellationToken ct = default) =>
        DeleteAsync($"{BaseUri}/{id}", ct);
}
