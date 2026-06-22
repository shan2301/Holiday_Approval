# Deployment Guide

Employee Leave Management System — production deployment options.

## Architecture

| Layer | Options |
|-------|---------|
| **Backend** | Azure App Service (zip or Docker) |
| **Database** | Azure SQL Database |
| **Frontend** | Azure Static Web Apps or Vercel |

---

## 1. Docker (local / container hosting)

### Quick start

```bash
cp .env.example .env
# Edit .env — set JWT_KEY and SA_PASSWORD

docker compose up --build
```

- API: http://localhost:8080
- Swagger: disabled in Production
- Health: http://localhost:8080/health
- Migrations run automatically (`Database__AutoMigrate=true`)

On first run, wait ~30 seconds for SQL Server to start, then restart the API if needed:

```bash
docker compose restart api
```

### Build image only

```bash
docker build -t leave-management-api ./backend/LeaveManagement.API
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1433;..." \
  -e Jwt__Key="YourStrongSecretKeyAtLeast32Characters" \
  leave-management-api
```

---

## 2. Azure SQL Database

1. Create **Azure SQL Server** + **SQL Database** in the Azure Portal.
2. Configure firewall: allow Azure services and your client IP.
3. Connection string format:

```
Server=tcp:YOUR-SERVER.database.windows.net,1433;
Database=LeaveManagementDb;
User ID=YOUR_ADMIN;
Password=YOUR_PASSWORD;
Encrypt=True;
TrustServerCertificate=False;
```

4. Run migrations (one-time):

```bash
cd backend/LeaveManagement.API
export ConnectionStrings__DefaultConnection="Server=tcp:..."
dotnet dotnet-ef database update
```

---

## 3. Backend — Azure App Service

### Option A: Zip deploy (no Docker)

1. Create **App Service** (Linux, .NET 8).
2. Set **Application settings** (Configuration):

| Setting | Example |
|---------|---------|
| `ConnectionStrings__DefaultConnection` | Azure SQL connection string |
| `Jwt__Key` | Strong secret (32+ chars) |
| `Jwt__Issuer` | LeaveManagementAPI |
| `Jwt__Audience` | LeaveManagementClient |
| `Cors__AllowedOrigins__0` | https://your-frontend.azurestaticapps.net |
| `ASPNETCORE_ENVIRONMENT` | Production |
| `Email__Enabled` | false (or configure SendGrid) |
| `Email__FrontendBaseUrl` | https://your-frontend-url |

3. Deploy:

```bash
cd backend/LeaveManagement.API
dotnet publish -c Release -o ./publish
az webapp deploy --resource-group YOUR_RG --name YOUR_API --src-path ./publish --type zip
```

Or use GitHub Actions: `.github/workflows/azure-api.yml`  
Set secret `AZURE_WEBAPP_PUBLISH_PROFILE`.

### Option B: Docker container on App Service

1. Create **Azure Container Registry** (ACR).
2. Build and push:

```bash
az acr build --registry YOUR_ACR --image leave-management-api:latest backend/LeaveManagement.API
```

3. Create App Service with **Docker** image from ACR.
4. Set the same application settings as Option A.
5. Set `UseHttpsRedirection` = `false` (Azure terminates TLS).

Or use: `.github/workflows/azure-api-docker.yml`

### Health check

Configure App Service health check path: `/health`

---

## 4. Frontend — Azure Static Web Apps

1. Update `leave-management-ui/src/app/environments/environment.production.ts`:

```typescript
apiUrl: 'https://YOUR-API.azurewebsites.net/api'
```

2. Build:

```bash
cd leave-management-ui
npm ci
npm run build -- --configuration=production
```

Output: `dist/leave-management-ui/browser`

3. Deploy via Azure Portal or GitHub Actions (`.github/workflows/azure-static-web-app.yml`).

4. Set repository variable `API_URL` for CI builds, or edit `environment.production.ts` before deploy.

5. `staticwebapp.config.json` handles Angular SPA routing.

---

## 5. Frontend — Vercel

1. Update `environment.production.ts` with your API URL.
2. Import project in Vercel; set:
   - **Root Directory**: `leave-management-ui`
   - **Build Command**: `npm run build -- --configuration=production`
   - **Output Directory**: `dist/leave-management-ui/browser`
3. `vercel.json` handles SPA rewrites.

4. Add your Vercel URL to API CORS:

```
Cors__AllowedOrigins__1=https://your-app.vercel.app
```

---

## Production checklist

- [ ] Strong `Jwt__Key` via environment variables (never commit secrets)
- [ ] Azure SQL firewall configured
- [ ] CORS includes production frontend URL(s)
- [ ] Migrations applied to Azure SQL
- [ ] Email provider configured (`Email__Enabled`, SendGrid or SMTP)
- [ ] `Email__FrontendBaseUrl` set to production frontend URL
- [ ] Swagger disabled (automatic when `ASPNETCORE_ENVIRONMENT=Production`)
- [ ] HTTPS enforced on frontend and API
- [ ] App Service health check: `/health`

---

## GitHub Actions

### CI (automatic on every push)

`.github/workflows/ci.yml` builds the API and Angular app. No secrets required.

### Azure deploy (manual)

Deploy workflows run only when you trigger them from **Actions → Run workflow**.

#### 1. Add repository variables

Go to **GitHub → Settings → Secrets and variables → Actions → Variables**:

| Variable | Example | Required for |
|----------|---------|--------------|
| `AZURE_WEBAPP_NAME` | `leave-api-prod` | API deploy (exact App Service name) |
| `API_URL` | `https://leave-api-prod.azurewebsites.net/api` | Frontend build |

#### 2. Add repository secrets

Same page → **Secrets** tab:

| Secret | How to get it |
|--------|----------------|
| `AZURE_WEBAPP_PUBLISH_PROFILE` | Azure Portal → **App Service** → **Download publish profile** (top toolbar). Paste the entire XML file contents. |
| `AZURE_STATIC_WEB_APPS_API_TOKEN` | Azure Portal → **Static Web App** → **Manage deployment token** → copy token |

#### 3. Run deploy workflows

1. Open **Actions** tab on GitHub
2. Select **Deploy API to Azure App Service** → **Run workflow** → **Run workflow**
3. Wait for green, then select **Deploy Frontend to Azure Static Web Apps** → **Run workflow**

Use **zip deploy** (`azure-api.yml`) OR **Docker** (`azure-api-docker.yml`), not both.

**Docker-only secrets:** `AZURE_CREDENTIALS` (service principal JSON), `AZURE_CONTAINER_REGISTRY` (ACR name without `.azurecr.io`)

---

## Environment variable reference

ASP.NET Core uses `__` for nested config:

| Variable | Description |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | SQL connection string |
| `Jwt__Key` | JWT signing key |
| `Jwt__AccessTokenMinutes` | 15 |
| `Jwt__RefreshTokenDays` | 7 |
| `Cors__AllowedOrigins__0` | Frontend URL |
| `Database__AutoMigrate` | true for Docker only |
| `UseHttpsRedirection` | false behind Azure/Docker proxy |
| `Email__SendGridApiKey` | SendGrid API key |
