namespace SmtOrders.Web.Components;

/// <summary>Formatting helpers shared by the pages.</summary>
public static class Display
{
    /// <summary>The newest of the created/updated timestamps (stored in UTC), shown in the browser's local time.</summary>
    public static string LastChange(DateTime createdAt, DateTime? updatedAt) =>
        DateTime.SpecifyKind(updatedAt ?? createdAt, DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
}
