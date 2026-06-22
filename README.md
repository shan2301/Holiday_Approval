# Holiday Approval — Employee Leave Management System

Full-stack leave management application with role-based workflows (Employee → Manager → HR).

## Stack

| Layer | Technology |
|-------|------------|
| Backend | ASP.NET Core 8, EF Core, SQL Server |
| Frontend | Angular 21, Bootstrap (Apple-inspired UI) |
| Auth | JWT + refresh tokens |

## Features

- Leave apply, approve, reject, cancel
- Manager team requests & dashboard
- HR admin: users, leave types, bank holidays, reports, audit log
- Email notifications (SMTP / SendGrid)
- Attendance calendar with bank holidays
- Docker deployment support

## Quick start

### Backend

```bash
cd backend/LeaveManagement.API
cp appsettings.Development.json.example appsettings.Development.json
# Edit appsettings.json and appsettings.Development.json with your DB & JWT secrets
dotnet run
```

API: `http://localhost:5163/api`

### Frontend

```bash
cd leave-management-ui
npm install
npm start
```

UI: `http://localhost:4200`

## Configuration

1. Copy `appsettings.Development.json.example` → `appsettings.Development.json`
2. Set SQL Server connection string in `appsettings.json`
3. Set a strong `Jwt:Key` (32+ characters)
4. See [DEPLOYMENT.md](DEPLOYMENT.md) for production deployment

## Project structure

```
backend/LeaveManagement.API/   # .NET API
leave-management-ui/           # Angular app
docker-compose.yml             # Local SQL Server + API
DEPLOYMENT.md                  # Azure / Vercel / Docker guide
```
