# Technology Stack

This project uses **only** the following technologies for application code:

---

## Backend: C# only

- **Framework:** ASP.NET Core 8.0 (.NET 8)
- **Language:** C# only — all server-side application code is written in C#
- **API:** REST API with JWT authentication
- **Real-time:** SignalR (C# hubs and services)
- **Data:** Entity Framework Core with SQL Server
- **Logging:** Serilog (C#)

**Backend locations:**
- `TaskManagement.API/` — all `.cs` files (Controllers, Services, Models, Data, Middleware, Hubs)

**Config/support files (not application logic):**
- `*.csproj`, `*.sln` — project/solution files
- `appsettings.json` — configuration
- `launchSettings.json` — run profile

---

## Frontend: React.js only

- **Library:** React 18
- **Language:** JavaScript only — all UI and client logic is written in JavaScript (`.js` files)
- **Routing:** React Router DOM
- **HTTP:** Axios
- **Real-time:** SignalR JavaScript client (@microsoft/signalr)
- **Styling:** CSS (`.css`)

**Frontend locations:**
- `taskmanagement-frontend/src/` — all `.js` and `.css` files (components, context, services)

**Config/support files (not application logic):**
- `package.json` — dependencies and scripts
- `public/index.html` — HTML shell
- `*.properties` — SonarQube config
- `*.ps1` — optional PowerShell scripts (e.g. run Sonar)

---

## Summary

| Layer   | Technology | File types        |
|--------|------------|-------------------|
| Backend | C# (ASP.NET Core 8) | `.cs`             |
| Frontend | React.js (JavaScript) | `.js`, `.css`, `.html` |

No other languages or frameworks are used for application code in this repository.
