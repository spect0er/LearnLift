# Deployment Guide — LearnLift

This application is pre-configured for easy deployment with:
- Externalized configuration via environment variables (`ConnectionStrings__DefaultConnection`, `SeedAdmin__Password`, `SeedTeacher__Password`)
- `ForwardedHeaders` middleware for reverse proxies (Azure App Service, Nginx, IIS)
- `GET /health` endpoint verifying app and SQL Server connectivity
- Safe log folder fallback (`Logging:RequestLogDirectory` defaults to `logs`, falling back to OS temp directory if read-only)
- Two database setup modes:
  1. **Automatic migrations on startup** (`Database__AutoMigrate=true`)
  2. **Manual idempotent SQL script** (`Database/deploy.sql`)

---

## Pre-Deployment Checklist

1. Change the default seeded passwords by setting `SeedAdmin__Password` and `SeedTeacher__Password` in your host environment variables (do not keep `Admin@123` / `Teacher@123` in production).
2. Ensure `ASPNETCORE_ENVIRONMENT=Production` is set on the host.
3. Verify `ConnectionStrings__DefaultConnection` points to your hosted SQL Server / Azure SQL database.
4. After deployment, test:
   - `GET https://<your-app-url>/health` → returns HTTP `200` with `"database": "Connected"`.
   - `GET https://<your-app-url>/Account/Login` → sign in with your admin/teacher credentials.
   - Run the Postman collection (`postman/LearnLift.postman_collection.json`) with `baseUrl` set to `https://<your-app-url>`.

---

## Option A (Recommended): Azure App Service + Azure SQL Database

Ideal for students using Azure for Students credits or the Free tier.

### 1. Create Azure SQL Database
1. Sign in to the [Azure Portal](https://portal.azure.com).
2. Click **Create a resource** → **SQL Database**.
3. Create a **Resource Group** (e.g., `rg-slowlearner`).
4. Enter **Database name**: `LearnLiftDb`.
5. Click **Create new** SQL Server (e.g., `sql-learnlift-<yourname>`), set a server admin login and password, and choose a nearby region.
6. Under **Compute + storage**, select the **Free / Basic** tier (or Azure SQL Database Free Offer).
7. On the **Networking** tab, set **Allow Azure services and resources to access this server** = **Yes**. Also click **Add current client IP address** so you can run `deploy.sql` from your PC if needed.
8. Create the database.

### 2. Create Azure App Service (Web App)
1. Click **Create a resource** → **Web App**.
2. Choose **Publish**: `Code`, **Runtime stack**: `.NET 8 (LTS)`, **Operating System**: `Linux` (or `Windows`), **Pricing plan**: `Free F1` or `Basic B1`.
3. Create the Web App.

### 3. Configure Connection String & App Settings
In your Web App → **Settings** → **Environment variables**:
1. Add **Connection string**:
   - Name: `DefaultConnection`
   - Value: `Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=LearnLiftDb;Persist Security Info=False;User ID=<admin-user>;Password=<admin-password>;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`
   - Type: `SQLAzure`
2. Add **App settings**:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `Database__AutoMigrate` = `true` (or `false` if you ran `Database/deploy.sql` manually)
   - `SeedAdmin__Password` = `<your-strong-admin-password>`
   - `SeedTeacher__Password` = `<your-strong-teacher-password>`
   - `Logging__RequestLogDirectory` = `/home/LogFiles/app-requests` (on Linux Azure) or `logs` (on Windows)

### 4. Publish from CLI or VS Code
```bash
cd LearnLift
dotnet publish -c Release -o ./publish
```
- **VS Code:** Install the **Azure App Service** extension, right-click `./publish` → **Deploy to Web App**.
- **Azure CLI:** Zip `./publish` into `app.zip` and run:
  ```bash
  az webapp deploy --resource-group rg-slowlearner --name <your-webapp-name> --src-path app.zip --type zip
  ```

### 5. Manual SQL Setup (if `Database__AutoMigrate=false`)
Open **Query editor** in Azure SQL Database (or SSMS / Azure Data Studio) and execute the contents of `Database/deploy.sql`.

---

## Option B: Free .NET + SQL Server Host (MonsterASP.NET / Somee)

1. Sign up and create a **.NET 8** website and an **MS SQL Server** database in the hosting control panel.
2. Copy the SQL Server connection string provided by the host.
3. Open the host's SQL Web Admin / SSMS and run `Database/deploy.sql` to create all tables, constraints, views (`vw_StudentPerformance`, `vw_SubjectAverage`), and stored procedures.
4. Publish locally:
   ```bash
   dotnet publish LearnLift/LearnLift.csproj -c Release -o ./publish
   ```
5. Set environment variables in the host control panel (or update `appsettings.Production.json` temporarily before upload if the host lacks env-var UI — never commit secrets to Git!):
   - `ConnectionStrings:DefaultConnection`
   - `SeedAdmin:Password`
   - `SeedTeacher:Password`
   - `Database:AutoMigrate` = `false` (since `deploy.sql` already created the schema)
6. Upload the contents of `./publish` via **FTP** or **Web Deploy** to `wwwroot` on the host.
7. Open `https://<your-domain>/health` to verify `"status": "Healthy"`.

---

## Option C: Docker (Any VPS / Cloud Container Host)

From the root directory (containing `Dockerfile` and `docker-compose.yml`):

```bash
# 1. Update passwords in docker-compose.yml first!
docker compose up --build -d
```

The app will be available at `http://localhost:8080` (with SQL Server 2022 running on container `db`).
To check logs:
```bash
docker compose logs -f web
```

To build and run the web container standalone against an external SQL Server:
```bash
docker build -t learnlift-web .
docker run -d -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Server=...;Database=LearnLiftDb;User Id=...;Password=...;TrustServerCertificate=True;" \
  -e Database__AutoMigrate=true \
  -e SeedAdmin__Password="StrongPassword!123" \
  learnlift-web
```

---

## Troubleshooting Common Errors

1. **`Login failed for user '...'` (SQL Server):**
   - Double-check username/password in `ConnectionStrings__DefaultConnection` and confirm SQL Authentication is enabled on the server.
2. **Azure SQL Firewall Error (`Client with IP address '...' is not allowed`):**
   - In Azure SQL Server → **Security** → **Networking**, enable **Allow Azure services and resources to access this server** and add your client IP.
3. **HTTP 500.30 ANCM In-Process / Out-Of-Process Startup Failure (IIS / Windows Hosting):**
   - Usually caused by a bad `DefaultConnection` string or missing DB permissions during startup `Migrate()`/`Seed()`. Check `stdout` logs in `logs/` or set `Database__AutoMigrate=false` and run `Database/deploy.sql` first.
4. **Missing .NET 8 Hosting Bundle / Runtime:**
   - Ensure the host has **.NET 8.0 ASP.NET Core Runtime** (and IIS Hosting Bundle on Windows) installed, or publish self-contained: `dotnet publish -c Release -r win-x64 --self-contained true`.
