using Serilog;
using SmtOrders.Application;
using SmtOrders.Infrastructure;

const string WebClientCorsPolicy = "WebClient";

// Bootstrap logger: used only until the host is built, so startup errors are still logged
Log.Logger = new LoggerConfiguration().WriteTo.Console()
                                      .CreateBootstrapLogger();

try
{
    Log.Information("Starting SmtOrders API");

    var builder = WebApplication.CreateBuilder(args);

    // Replaces the default logging with Serilog, configured from appsettings.json
    builder.Services.AddSerilog((services, config) => config
           .ReadFrom.Configuration(builder.Configuration)
           .ReadFrom.Services(services)
           .Enrich.FromLogContext());

    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddApplicationServices();

    // The Blazor WebAssembly front end runs on its own origin, so the browser needs CORS to call the API
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options => options.AddPolicy(WebClientCorsPolicy, policy => policy
           .WithOrigins(allowedOrigins)
           .AllowAnyHeader()
           .AllowAnyMethod()));

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseCors(WebClientCorsPolicy);
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    // HostAbortedException is thrown on purpose by 'dotnet ef' tooling, so it is not a real crash
    Log.Fatal(ex, "SmtOrders API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}