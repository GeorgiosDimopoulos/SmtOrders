# Build context is the repository root: docker build -f SmtOrders.Api/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so the package layer is cached until a project file changes
COPY SmtOrders.Domain/SmtOrders.Domain.csproj SmtOrders.Domain/
COPY SmtOrders.Application/SmtOrders.Application.csproj SmtOrders.Application/
COPY SmtOrders.Infrastructure/SmtOrders.Infrastructure.csproj SmtOrders.Infrastructure/
COPY SmtOrders.Api/SmtOrders.Api.csproj SmtOrders.Api/
RUN dotnet restore SmtOrders.Api/SmtOrders.Api.csproj

COPY SmtOrders.Domain/ SmtOrders.Domain/
COPY SmtOrders.Application/ SmtOrders.Application/
COPY SmtOrders.Infrastructure/ SmtOrders.Infrastructure/
COPY SmtOrders.Api/ SmtOrders.Api/
RUN dotnet publish SmtOrders.Api/SmtOrders.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
# The SQLite file and the Serilog files are written here, so the non-root user must own them
RUN mkdir -p /app/data /app/logs && chown -R $APP_UID /app/data /app/logs
COPY --from=build /app/publish .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__DefaultConnection="Data Source=/app/data/smtorders.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "SmtOrders.Api.dll"]
