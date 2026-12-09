using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SmtOrders.Application;
using SmtOrders.Application.Interfaces.IServices;
using SmtOrders.Infrastructure;
using SmtOrders.Infrastructure.Auth;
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

    // JWT bearer authentication: the token is issued by AuthController and validated here on every request
    var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
    if (jwt.Key.Length < 32)
        throw new InvalidOperationException("Jwt:Key must be set to at least 32 characters (user-secrets or the Jwt__Key environment variable).");

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        });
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

        // Seeds the first account so there is someone to log in as; skipped when the credentials are not configured
        var seedUsername = builder.Configuration["Auth:SeedUsername"];
        var seedPassword = builder.Configuration["Auth:SeedPassword"];
        if (!string.IsNullOrWhiteSpace(seedUsername) && !string.IsNullOrWhiteSpace(seedPassword))
            await scope.ServiceProvider.GetRequiredService<IAuthService>().EnsureUserAsync(seedUsername, seedPassword);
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