# Build context is the repository root (see docker-compose.yml)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY SmtOrders.Web/SmtOrders.Web.csproj SmtOrders.Web/
COPY SmtOrders.Application/SmtOrders.Application.csproj SmtOrders.Application/
COPY SmtOrders.Domain/SmtOrders.Domain.csproj SmtOrders.Domain/
RUN dotnet restore SmtOrders.Web/SmtOrders.Web.csproj

COPY SmtOrders.Web/ SmtOrders.Web/
COPY SmtOrders.Application/ SmtOrders.Application/
COPY SmtOrders.Domain/ SmtOrders.Domain/
RUN dotnet publish SmtOrders.Web/SmtOrders.Web.csproj -c Release -o /out --no-restore

FROM nginx:alpine AS final
COPY --from=build /out/wwwroot /usr/share/nginx/html
COPY docker/nginx.conf /etc/nginx/conf.d/default.conf
# Runs on container start, before nginx: writes appsettings.Production.json from $API_BASE_URL
COPY docker/40-api-base-url.sh /docker-entrypoint.d/40-api-base-url.sh
RUN chmod +x /docker-entrypoint.d/40-api-base-url.sh
ENV API_BASE_URL=http://localhost:8080
EXPOSE 80
