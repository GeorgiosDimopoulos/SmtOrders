namespace SmtOrders.Web.Services;

/// <summary>Thrown when the API answers with an error status code.</summary>
public class ApiException(string message) : Exception(message);
