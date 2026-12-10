namespace SmtOrders.Application.Options;

/// <summary>The single admin login, bound from the "Auth" config section. Keep the password out of source control.</summary>
public class AuthOptions
{
    public const string SectionName = "Auth";

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
