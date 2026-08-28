# Requirements

## Runtime

- .NET SDK 8.0 or later
- Node.js 18 or later (Node.js 20 LTS recommended)
- npm 9 or later
- SQL Server LocalDB (development) or SQL Server Express/Server

## Backend packages

Backend dependencies are versioned in `TaskManagement.API/TaskManagement.API.csproj` and restored with:

```bash
dotnet restore TaskManagementSystem.sln
```

## Frontend packages

Frontend dependencies are versioned in `taskmanagement-frontend/package.json` and locked in `taskmanagement-frontend/package-lock.json`.

```bash
npm ci --prefix taskmanagement-frontend
```

## Configuration

- Review `TaskManagement.API/appsettings.json` before running the API.
- For real deployments, supply `ConnectionStrings__DefaultConnection` and `JwtSettings__SecretKey` through environment variables or .NET user secrets.
- Copy `taskmanagement-frontend/.env.example` to a local `.env` only when you need to override the frontend port.
