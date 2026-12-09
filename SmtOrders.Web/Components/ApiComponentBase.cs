using Microsoft.AspNetCore.Components;
using SmtOrders.Web.Services;

namespace SmtOrders.Web.Components;

/// <summary>
/// Base for pages that call the API: tracks a busy flag and turns API failures into a message for the user.
/// </summary>
public abstract class ApiComponentBase : ComponentBase
{
    protected bool IsBusy { get; private set; }
    protected string? ErrorMessage { get; set; }

    /// <summary>Runs an API call and returns false (with <see cref="ErrorMessage"/> set) if it failed.</summary>
    protected async Task<bool> RunAsync(Func<Task> action)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await action();
            return true;
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not reach the API. Check that SmtOrders.Api is running.";
        }
        finally
        {
            IsBusy = false;
        }

        return false;
    }
}
