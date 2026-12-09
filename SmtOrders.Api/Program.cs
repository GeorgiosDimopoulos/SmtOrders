using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SmtOrders.Application;
using SmtOrders.Infrastructure;
using SmtOrders.Infrastructure.DataAccess;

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

    // Users live in the same SQLite database; Identity issues bearer tokens for the Web app
    builder.Services.AddIdentityApiEndpoints<IdentityUser>()
                    .AddEntityFrameworkStores<AppDbContext>();
    builder.Services.AddAuthorization();

    // Allow the Blazor WASM front end (a different origin) to call the API
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    builder.Services.AddCors(options => options.AddPolicy("WebClient", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

    var app = builder.Build();

    // Creates the database (or applies pending migrations) so a fresh server works without running 'dotnet ef' by hand
    using (var scope = app.Services.CreateScope())
    {
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
        await SeedDemoUserAsync(scope.ServiceProvider, app.Configuration);
    }

    app.UseSerilogRequestLogging();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseCors("WebClient");
    app.UseAuthentication();
    app.UseAuthorization();

    // POST /api/auth/login, /api/auth/refresh, ... (no auth needed)
    app.MapGroup("/api/auth").MapIdentityApi<IdentityUser>();
    // Every controller endpoint now needs a valid token
    app.MapControllers().RequireAuthorization();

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

// Creates the login from the DemoUser section if it does not exist yet, so a fresh database has one user
static async Task SeedDemoUserAsync(IServiceProvider services, IConfiguration config)
{
    var email = config["DemoUser:Email"];
    var password = config["DemoUser:Password"];
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        return;

    var users = services.GetRequiredService<UserManager<IdentityUser>>();
    if (await users.FindByEmailAsync(email) is not null)
        return;

    var result = await users.CreateAsync(new IdentityUser { UserName = email, Email = email }, password);
    if (!result.Succeeded)
        Log.Warning("Could not create demo user {Email}: {Errors}", email,
            string.Join(", ", result.Errors.Select(e => e.Description)));
}
