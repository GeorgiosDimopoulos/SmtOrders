# Build context is the repository root: docker build -f SmtOrders.Web/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY SmtOrders.Domain/SmtOrders.Domain.csproj SmtOrders.Domain/
COPY SmtOrders.Application/SmtOrders.Application.csproj SmtOrders.Application/
COPY SmtOrders.Web/SmtOrders.Web.csproj SmtOrders.Web/
RUN dotnet restore SmtOrders.Web/SmtOrders.Web.csproj

COPY SmtOrders.Domain/ SmtOrders.Domain/
COPY SmtOrders.Application/ SmtOrders.Application/
COPY SmtOrders.Web/ SmtOrders.Web/
RUN dotnet publish SmtOrders.Web/SmtOrders.Web.csproj -c Release -o /app/publish --no-restore

# Blazor WASM is static files once published, so nginx serves it
FROM nginx:alpine AS final
COPY SmtOrders.Web/docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

# The browser calls the API directly, so the address must be the one the browser can reach
ARG API_BASE_URL=http://localhost:5119
RUN rm -f /usr/share/nginx/html/appsettings.json.br /usr/share/nginx/html/appsettings.json.gz \
 && printf '{\n  "ApiBaseUrl": "%s"\n}\n' "$API_BASE_URL" > /usr/share/nginx/html/appsettings.json
EXPOSE 80
