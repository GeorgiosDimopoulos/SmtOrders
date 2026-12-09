---
name: docker
description: Use when changing the Dockerfiles, docker-compose.yml, ports, the API address, CORS origins, or anything about how SmtOrders is containerized or deployed.
---

# Docker (SmtOrders)

Two images, one compose file at the repo root:

| Service | Dockerfile | Image | Host port → container |
|---|---|---|---|
| `api` | `SmtOrders.Api/Dockerfile` | `aspnet:10.0`, non-root `$APP_UID` | `5119 → 8080` |
| `web` | `SmtOrders.Web/Dockerfile` | `nginx:alpine` serving the published WASM `wwwroot` | `5044 → 80` |

The build context is always the repo root (`docker build -f <Project>/Dockerfile .`), because each image needs the projects it references.

## Rules

- Keep the two-stage layout: copy only the `.csproj` files and `dotnet restore` first, then copy the sources and `dotnet publish`. Add a `COPY` for both stages when a project gains a new project reference.
- The API keeps state only in `/app/data` (SQLite, through `ConnectionStrings__DefaultConnection`) and `/app/logs` (Serilog). Both are created and chowned in the Dockerfile and mounted as named volumes. Anything new that writes to disk goes under one of them.
- The schema comes from `Database.Migrate()` in `Program.cs` at startup. Don't add `dotnet ef` steps or ship a `.db` file in an image.
- The browser calls the API directly, not through nginx. So three values must agree:
  1. the `api` host port in `docker-compose.yml`,
  2. the `API_BASE_URL` build arg of `web` (written into `wwwroot/appsettings.json` at image build),
  3. the Web origin (`http://localhost:<web host port>`) in `Cors:AllowedOrigins` of the API's `appsettings.json` (or a `Cors__AllowedOrigins__N` env var on `api`).
  Changing one port means checking all three.
- The compose ports match the `dotnet run` ports on purpose, so the existing CORS list works. They can't run at the same time.
- `nginx.conf` falls back to `index.html` so deep links like `/orders/5` work. Keep that.
- Secrets never go in a Dockerfile, compose file or build arg. Use env vars from an untracked `.env` (gitignored).
- Keep `.dockerignore` excluding `bin/`, `obj/`, `logs/`, `*.db` and `.git/`.

## Verify after a change

```bash
docker compose up --build -d
curl -s localhost:5119/api/orders            # 200 and JSON
curl -s localhost:5044/appsettings.json      # ApiBaseUrl points at the API
curl -s -o /dev/null -w "%{http_code}\n" localhost:5044/orders/1   # 200 (SPA fallback)
docker compose logs api | tail               # no startup errors
docker compose down                          # add -v to also wipe the database
```

Then open http://localhost:5044 and check that the orders list loads (a CORS error shows in the browser console).
