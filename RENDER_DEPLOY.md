# Deploying to Render

## 1. Push to GitHub
Push this repository to a GitHub (or GitLab) repo.

## 2. Create a Web Service on Render
- Go to https://render.com → New → Web Service
- Connect your GitHub repo
- **Runtime**: Docker
- **Dockerfile Path**: `./Dockerfile`
- **Branch**: main (or your default branch)

## 3. Set Environment Variables on Render
In the Render dashboard → Environment, add:

| Key | Value |
|-----|-------|
| `ConnectionStrings__DefaultConnection` | `Host=<your-render-pg-host>;Database=<db>;Username=<user>;Password=<pass>;SSL Mode=Require;Trust Server Certificate=true` |
| `Jwt__Key` | your-strong-secret (min 32 chars) |
| `Jwt__Issuer` | QuantityMeasurementApp.Api |
| `Jwt__Audience` | QuantityMeasurementApp.Api |
| `Authentication__Google__ClientId` | your Google client ID |
| `Authentication__Google__ClientSecret` | your Google client secret |
| `ASPNETCORE_ENVIRONMENT` | Production |

> **Note:** ASP.NET Core maps `__` in env var names to `:` in config, so
> `ConnectionStrings__DefaultConnection` maps to `ConnectionStrings:DefaultConnection`.

## 4. PostgreSQL on Render
- Create a PostgreSQL database on Render (free tier available)
- Copy the **Internal Database URL** from the Render PostgreSQL dashboard
- Convert to Npgsql format:
  `postgresql://user:password@host/dbname` →
  `Host=host;Database=dbname;Username=user;Password=password;SSL Mode=Require;Trust Server Certificate=true`

## 5. Migrations
Migrations run automatically on startup via `db.Database.Migrate()` in `Program.cs`.
No manual migration step needed.
