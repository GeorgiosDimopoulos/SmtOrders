using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SmtOrders.Web;
using SmtOrders.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// The API runs as a separate app, so its address comes from wwwroot/appsettings.json
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
                 ?? throw new InvalidOperationException("ApiBaseUrl is missing from wwwroot/appsettings.json.");

builder.Services.AddApiClients(new Uri(apiBaseUrl));

await builder.Build().RunAsync();
