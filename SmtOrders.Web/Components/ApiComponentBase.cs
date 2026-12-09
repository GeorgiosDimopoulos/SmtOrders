using Microsoft.AspNetCore.Components;

namespace SmtOrders.Web.Components;

/// <summary>Base class for pages that call the API: tracks a busy flag and turns failures into a message.</summary>
public abstract class ApiComponentBase : ComponentBase
{
    protected bool IsBusy { get; private set; }

    protected string? ErrorMessage { get; set; }

    /// <summary>Runs an API call. Returns true on success; on failure sets <see cref="ErrorMessage"/> and returns false.</summary>
    protected async Task<bool> RunAsync(Func<Task> action)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await action();
            return true;
        }
        catch (HttpRequestException ex)
        {
            ErrorMessage = ex.StatusCode is { } code
                ? $"The API rejected the request ({(int)code} {code})."
                : "Could not reach the API. Is SmtOrders.Api running?";
            return false;
        }
        finally
        {
            IsBusy = false;
            StateHasChanged();
        }
    }
}
