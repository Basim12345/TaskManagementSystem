# Task Management System

A full-stack **Task Management** application built with an **ASP.NET Core 8 Web API** backend and a **React 18** frontend. It features JWT authentication with role-based access, real-time task updates via SignalR, admin analytics, file import/export, and structured Serilog logging.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![SignalR](https://img.shields.io/badge/Real--time-SignalR-9C27B0)
![Tests](https://img.shields.io/badge/Tests-xUnit%20%7C%20Jest-green)
![License](https://img.shields.io/badge/License-MIT-blue)

---

## Features

- **User Authentication & Authorization** — JWT-based login/register with hashed passwords (ASP.NET Identity)
- **Role-Based Access** — `Admin` and `User` roles; admins see all tasks and analytics
- **Task CRUD** — create, read, update, delete tasks with status (`Pending`, `InProgress`, `Completed`) and priority (`Low`, `Medium`, `High`)
- **Real-Time Updates** — SignalR pushes task created/updated/deleted events to all connected clients instantly
- **Dashboard Statistics** — live counts of pending / in-progress / completed / total tasks
- **Search & Filtering** — server-side search plus client-side status/priority filters
- **Import & Export** — export tasks to JSON or CSV, bulk-import from JSON
- **Admin Analytics** — overview metrics, per-user performance, task creation trends, chart data
- **Notifications** — in-app notification center fed by SignalR events
- **Structured Logging** — Serilog to console, rolling files, and optional SQL Server sink
- **Global Exception Handling** — custom middleware keeps stack traces out of API responses
- **Unit Tests** — xUnit tests for controllers/services (backend) and Jest tests (frontend)

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 8.0 Web API (C#), Entity Framework Core, ASP.NET Identity |
| Database | SQL Server (LocalDB for development) |
| Real-time | SignalR |
| Auth | JWT Bearer tokens |
| Logging | Serilog |
| Testing | xUnit + Moq (backend), Jest + React Testing Library (frontend) |
| Frontend | React 18 (JavaScript), React Router, Axios, @microsoft/signalr |
| Code Quality | SonarQube (optional, see below) |

## Architecture

```
┌─────────────────────┐         HTTP/REST + SignalR        ┌──────────────────────┐
│   React Frontend    │ ◄────────────────────────────────► │   ASP.NET Core API   │
│  localhost:3000     │      JWT in Authorization header    │   localhost:5000     │
└─────────────────────┘                                     └──────────┬───────────┘
                                                             │ EF Core   │ Serilog
                                                        ┌────▼────┐  ┌───▼────────┐
                                                        │ SQL DB  │  │ Logs/files │
                                                        └─────────┘  └────────────┘
```

```
TaskManagementSystem/
├── TaskManagement.API/            # Backend (ASP.NET Core 8)
│   ├── Controllers/               # Auth, Tasks, User, Analytics endpoints
│   ├── Services/                  # Business logic (Auth, Task, Analytics)
│   ├── Models/                    # Entities + DTOs
│   ├── Data/                      # DbContext, migrations, seeder
│   ├── Hubs/                      # SignalR hub (/taskHub)
│   ├── Middleware/                # Global exception handling
│   └── Program.cs                 # App composition & configuration
├── TaskManagement.Tests/          # xUnit test suite
├── taskmanagement-frontend/       # Frontend (React 18)
│   ├── src/components/            # Dashboard, Tasks, Auth, Admin, Layout, Notifications
│   ├── src/context/               # React contexts (theme, notifications)
│   └── src/services/api.js        # Axios instance + SignalR connection
├── scripts/                       # Dev helper scripts (port cleanup, delayed start)
├── .github/workflows/ci.yml       # CI: build + test both apps
└── docker-compose.sonar.yml       # Optional local SonarQube server
```

## Getting Started

### Prerequisites

| Tool | Version | Check |
|---|---|---|
| .NET SDK | 8.0+ | `dotnet --version` |
| Node.js | 18+ | `node -v` |
| SQL Server | LocalDB (ships with Visual Studio) or Express | `sqllocaldb info` |

### Quick Start (one command)

```bash
npm run setup      # installs root and React dependencies
npm start          # starts frontend :3000 and backend :5000 together
```

This works on Windows with SQL Server LocalDB. For Docker and macOS/Linux setup, see the full [SETUP_GUIDE.md](SETUP_GUIDE.md).

### Manual Setup

**Backend**

```bash
cd TaskManagement.API
dotnet run                    # serves API + Swagger on http://localhost:5000
```

The API applies its migrations automatically on startup; `dotnet ef` is not required for normal local setup.

- Swagger UI: http://localhost:5000/swagger
- SignalR hub: http://localhost:5000/taskHub

**Frontend**

```bash
cd taskmanagement-frontend
npm install
npm start                     # opens http://localhost:3000
```

### Demo Accounts (auto-seeded)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@taskmanagement.com` | `Admin@123` |
| User | `user@taskmanagement.com` | `User@123` |

## API Reference

All routes require the `Authorization: Bearer <token>` header except register/login.

| Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/api/auth/register` | Register a new user | Public |
| POST | `/api/auth/login` | Login, returns JWT + roles | Public |
| GET | `/api/tasks` | List current user's tasks (all if admin) | User/Admin |
| GET | `/api/tasks/{id}` | Get a single task | Owner/Admin |
| POST | `/api/tasks` | Create a task | User/Admin |
| PUT | `/api/tasks/{id}` | Update a task | Owner/Admin |
| DELETE | `/api/tasks/{id}` | Delete a task | Owner/Admin |
| GET | `/api/tasks/statistics` | Dashboard counters | User/Admin |
| GET | `/api/tasks/search-filter` | Search/filter by term, status, priority, category | User/Admin |
| GET | `/api/tasks/export` | Export tasks as JSON | User/Admin |
| GET | `/api/tasks/export/csv` | Export tasks as CSV | User/Admin |
| POST | `/api/tasks/import` | Bulk import from JSON | User/Admin |
| GET | `/api/user/profile` | Current user profile | User/Admin |
| GET | `/api/user/all` | All users | Admin |
| DELETE | `/api/user/{id}` | Delete a regular user and their assigned tasks | Admin |
| GET | `/api/analytics/overview` | Aggregate metrics | Admin |
| GET | `/api/analytics/user-performance` | Per-user completion stats | Admin |
| GET | `/api/analytics/task-trend?days=30` | Creation trend | Admin |
| GET | `/api/analytics/charts` | Chart datasets | Admin |

**SignalR events** broadcast on `/taskHub`: `TaskCreated`, `TaskUpdated`, `TaskDeleted`.

## Running Tests

```bash
# Backend (xUnit)
dotnet test

# Frontend (Jest)
cd taskmanagement-frontend
npm test -- --watchAll=false
```

## Logging

Serilog writes application logs to multiple destinations (configurable via `appsettings.json` → `Serilog`):

| Destination | Content | Config |
|---|---|---|
| Console | Information and above | Always on |
| `logs/TaskManagement.API-YYYYMMDD.txt` | Everything | `Serilog:LogPath` |
| `logs/TaskManagement.API-errors-YYYYMMDD.txt` | Error/Fatal only | `Serilog:ErrorLogPath` |
| SQL table `ApplicationLogs` | Warning and above | `Serilog:EnableDatabaseSink` |

## Code Quality (Optional — SonarQube)

```bash
docker-compose -f docker-compose.sonar.yml up -d   # local SonarQube at http://localhost:9000
```

Then run `TaskManagement.API/run-sonar.ps1` or `cd taskmanagement-frontend && npm run sonar`. Default local login is `admin`/`admin`.

## Configuration & Security Notes

- Connection string lives in `TaskManagement.API/appsettings.json` (`ConnectionStrings:DefaultConnection`) — defaults to LocalDB.
- The JWT signing key is configured under `JwtSettings:SecretKey`. **Change this value before any real deployment**, and prefer environment variables or `dotnet user-secrets` over committing secrets.
- Frontend `.env` supports `PORT` (see `.env.example`). Only non-local `.env.*` files are gitignored; never commit real secrets.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## Requirements and Security

- See [REQUIREMENTS.md](REQUIREMENTS.md) for local setup requirements.
- See [SETUP_GUIDE.md](SETUP_GUIDE.md) for a fresh-clone setup on Windows, macOS, or Linux.
- See [SECURITY.md](SECURITY.md) before deploying outside development.

## Author

**Syed Basim Ali** — FAST University (Fintech) · 10 Pearls Internship Project

## License

This project is licensed under the [MIT License](LICENSE).
