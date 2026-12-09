# Build context is the repository root (see docker-compose.yml)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only project files first so the restore layer is cached until dependencies change
COPY SmtOrders.Api/SmtOrders.Api.csproj SmtOrders.Api/
COPY SmtOrders.Application/SmtOrders.Application.csproj SmtOrders.Application/
COPY SmtOrders.Domain/SmtOrders.Domain.csproj SmtOrders.Domain/
COPY SmtOrders.Infrastructure/SmtOrders.Infrastructure.csproj SmtOrders.Infrastructure/
RUN dotnet restore SmtOrders.Api/SmtOrders.Api.csproj

COPY SmtOrders.Api/ SmtOrders.Api/
COPY SmtOrders.Application/ SmtOrders.Application/
COPY SmtOrders.Domain/ SmtOrders.Domain/
COPY SmtOrders.Infrastructure/ SmtOrders.Infrastructure/
RUN dotnet publish SmtOrders.Api/SmtOrders.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# SQLite database lives in /data (mount a volume there); Serilog writes to /app/logs
RUN mkdir -p /data /app/logs && chown -R $APP_UID /data /app/logs
USER $APP_UID

ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__DefaultConnection="Data Source=/data/smtorders.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "SmtOrders.Api.dll"]
