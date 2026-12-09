---
name: docker
description: Use when changing the Dockerfiles, docker-compose.yml, docker/ scripts, ports, the API address, CORS origins, or anything about how SmtOrders is containerized or deployed.
---

# Docker (SmtOrders)

Two images, one compose file at the repo root:

| Service | Dockerfile | Image | Host port → container |
|---|---|---|---|
| `api` | `SmtOrders.Api/Dockerfile` | `aspnet:10.0`, non-root `$APP_UID` | `8080 → 8080` |
| `web` | `SmtOrders.Web/Dockerfile` | `nginx:alpine` serving the published WASM `wwwroot` | `8081 → 80` |

The build context is always the repo root (`docker build -f <Project>/Dockerfile .`), because each image needs the projects it references. Shared files for the Web image live in `docker/` (`nginx.conf`, `40-api-base-url.sh`).

## Rules

- Keep the two-stage layout: copy only the `.csproj` files and `dotnet restore` first, then copy the sources and `dotnet publish`. When a project gains a new project reference, add its `COPY` lines in both places.
- The API keeps state only in `/data` (SQLite, through `ConnectionStrings__DefaultConnection`) and `/app/logs` (Serilog). Both are created and chowned in the Dockerfile and mounted as named volumes. Anything new that writes to disk goes under one of them.
- The schema comes from `Database.Migrate()` in `Program.cs` at startup. Don't add `dotnet ef` steps or ship a `.db` file in an image.
- The browser calls the API directly, not through nginx, so addresses are the ones the browser sees (`localhost:<host port>`), never compose service names. Three values must agree:
  1. the `api` host port in `docker-compose.yml`,
  2. `API_BASE_URL` on `web`, which `docker/40-api-base-url.sh` writes into `appsettings.Production.json` when the container starts (no rebuild needed),
  3. `Cors__AllowedOrigins__0` on `api`, the Web origin `http://localhost:<web host port>`.
  Changing one port means checking all three.
- `docker/nginx.conf` falls back to `index.html` for deep links like `/orders/5` and serves `appsettings*.json` with `no-store`. Keep both.
- `*.sh` files must stay LF (`.gitattributes`), or the entrypoint script fails in the Alpine image.
- Secrets never go in a Dockerfile, compose file or image. Use env vars from an untracked `.env` (gitignored).
- CI (`.github/workflows/ci.yml`) runs `docker compose build`, so a broken Dockerfile fails the PR.

## Verify after a change

```bash
docker compose up --build -d
curl -s localhost:8080/api/orders                       # 200 and JSON
curl -s localhost:8081/appsettings.Production.json      # ApiBaseUrl points at the API
curl -s -o /dev/null -w "%{http_code}\n" localhost:8081/orders/1   # 200 (SPA fallback)
docker compose logs api | tail                          # no startup errors
docker compose down                                     # add -v to also wipe the database
```

Then open http://localhost:8081 and check that the orders list loads (a CORS error shows in the browser console).
