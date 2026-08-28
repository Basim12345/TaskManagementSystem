# Setup Guide

This guide starts the application from a fresh clone. The API applies its Entity Framework migrations and seeds the demo accounts automatically on first startup.

## 1. Install prerequisites

- Git
- .NET SDK 8.0 or later
- Node.js 20 LTS (Node.js 18+ also works)
- One database option below

Check the tools:

```bash
git --version
dotnet --version
node --version
npm --version
```

## 2. Clone and install dependencies

```bash
git clone https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
cd YOUR-REPOSITORY
npm run setup
```

`npm run setup` installs the root development runner and the React frontend dependencies.

## 3. Choose a database

### Option A: Windows LocalDB

Use this option on Windows when SQL Server LocalDB is installed (it is included with many Visual Studio installations).

```powershell
sqllocaldb info
npm start
```

### Option B: Docker SQL Server (Windows, macOS, or Linux)

Install Docker Desktop, then start the development database:

```bash
docker compose -f docker-compose.dev.yml up -d
```

Set the API connection string in the same terminal before starting the app.

PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=localhost,1433;Database=TaskManagementDb;User Id=sa;Password=TaskManagement_Dev_2026!;TrustServerCertificate=True'
npm start
```

macOS/Linux shell:

```bash
export ConnectionStrings__DefaultConnection='Server=localhost,1433;Database=TaskManagementDb;User Id=sa;Password=TaskManagement_Dev_2026!;TrustServerCertificate=True'
npm start
```

The password in this guide is for local development only. Use a different, secret value for a real deployment.

## 4. Open the app

- Frontend: http://localhost:3000
- API and Swagger: http://localhost:5000/swagger

Demo accounts:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@taskmanagement.com` | `Admin@123` |
| User | `user@taskmanagement.com` | `User@123` |

Stop both frontend and backend with `Ctrl+C`. For Docker SQL Server, stop the database with:

```bash
docker compose -f docker-compose.dev.yml down
```

## Troubleshooting

- **Port already in use:** close the earlier `npm start` terminal, then retry.
- **Database connection error:** ensure LocalDB is installed/running, or start the Docker database and set the connection-string environment variable above.
- **Fresh frontend install fails:** delete only `taskmanagement-frontend/node_modules`, then run `npm run setup` again.
