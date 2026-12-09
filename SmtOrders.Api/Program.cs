using Serilog;
using SmtOrders.Application;
using SmtOrders.Infrastructure;

// Bootstrap logger: catches errors that happen before the host (and its configuration) is built.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting SmtOrders API");

    var builder = WebApplication.CreateBuilder(args);

    // Replace the default logging providers with Serilog, configured from the "Serilog" section of appsettings.
    // Application and Infrastructure keep using ILogger<T>; Serilog only lives here in the host.
    builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // Add services to the container.
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddApplicationServices();

    var app = builder.Build();

    // One structured log line per HTTP request (method, path, status code, elapsed ms).
    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "SmtOrders API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
