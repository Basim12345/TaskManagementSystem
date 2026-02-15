# Task Management System

A full-stack **Task Management** application with a **C# (ASP.NET Core 8)** backend and a **React.js (JavaScript)** frontend. It includes user authentication, CRUD tasks, real-time updates via SignalR, notifications, admin analytics, and optional SonarQube integration for code quality.

---

## Table of Contents

- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Running the Application](#running-the-application)
- [Running Tests](#running-tests)
- [Documentation](#documentation)
- [Optional: SonarQube](#optional-sonarqube)
- [License](#license)

---

## Tech Stack

| Layer    | Technology |
|----------|------------|
| **Backend**  | C# · ASP.NET Core 8 · Entity Framework Core · SQL Server · JWT · SignalR · Serilog |
| **Frontend** | React 18 · JavaScript · React Router · Axios · SignalR client · Recharts (analytics) |

- **Backend:** All server-side code is in **C#** only (`TaskManagement.API/`).
- **Frontend:** All UI and client logic is in **React.js with JavaScript** only (`taskmanagement-frontend/`).

See [TECH_STACK.md](TECH_STACK.md) for details.

---

## Project Structure

```
TaskManagementSystem/
├── TaskManagement.API/          # Backend (C#)
│   ├── Controllers/             # API controllers (Auth, Tasks, User, Analytics)
│   ├── Services/                # Business logic (Auth, Task, Analytics)
│   ├── Models/                  # Entities, DTOs
│   ├── Data/                    # DbContext, migrations, seed
│   ├── Hubs/                    # SignalR hubs
│   ├── Middleware/              # Exception handling, etc.
│   ├── Program.cs
│   ├── appsettings.json
│   ├── sonar-project.properties
│   └── run-sonar.ps1
├── taskmanagement-frontend/     # Frontend (React.js)
│   ├── public/
│   ├── src/
│   │   ├── components/          # UI components, Layout, Auth, Tasks, Admin, Notifications
│   │   ├── context/             # React context (e.g. Notification)
│   │   ├── services/            # API client (axios, SignalR)
│   │   └── App.js
│   ├── package.json
│   ├── sonar-project.properties
│   └── run-sonar.ps1
├── README.md                    # This file
├── TECH_STACK.md
├── GITHUB_SUBMISSION_GUIDE.md   # How to submit (terminal) / how to clone and run
├── GITHUB_UPLOAD_ALTERNATIVES.md # Upload without terminal (GitHub Desktop or web)
├── QUICK_START.md               # Short backend/frontend commands
├── BACKEND_RUN_GUIDE.md         # Detailed backend guide
├── FRONTEND_RUN_GUIDE.md        # Detailed frontend guide
├── SONARQUBE_SETUP.md           # SonarQube setup and usage
├── docker-compose.sonar.yml     # Optional SonarQube server
└── .gitignore
```

---

## Prerequisites

Before running the project, install:

| Requirement | Used for | How to check |
|-------------|----------|--------------|
| **.NET 8 SDK** | Backend | `dotnet --version` |
| **SQL Server LocalDB** (or SQL Server) | Backend database | Usually with Visual Studio or [download](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) |
| **Node.js** (v16+; v18+ for Sonar frontend) | Frontend | `node --version` |
| **npm** | Frontend | `npm --version` |

---

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/TaskManagementSystem.git
   cd TaskManagementSystem
   ```

2. **Backend: restore and run**
   ```powershell
   cd TaskManagement.API
   dotnet restore
   dotnet build
   dotnet run
   ```
   - API: **http://localhost:5000**  
   - Swagger: **http://localhost:5000/swagger**

3. **Frontend: install and run** (in a **new** terminal)
   ```powershell
   cd taskmanagement-frontend
   npm install
   npm start
   ```
   - App: **http://localhost:3000**

4. **Use the app**  
   Open **http://localhost:3000** in a browser. Register or log in, then create and manage tasks. The backend must be running for the frontend to work.

---

## Running the Application

### Backend (C#)

From the **project root**:

```powershell
cd TaskManagement.API
dotnet run
```

- **API base:** http://localhost:5000  
- **Swagger UI:** http://localhost:5000/swagger  
- **SignalR hub:** http://localhost:5000/taskHub  

Stop with `Ctrl + C`.

### Frontend (React.js)

From the **project root** (with backend already running):

```powershell
cd taskmanagement-frontend
npm install   # first time only
npm start
```

- **App:** http://localhost:3000  

Stop with `Ctrl + C`.

**Note:** Start the **backend first**, then the frontend.

---

## Running Tests

### Backend (C#)

```powershell
cd TaskManagement.API
dotnet test
```

### Frontend (React / Jest)

```powershell
cd taskmanagement-frontend
npm test
```

Run once (CI-style):

```powershell
npm test -- --watchAll=false
```

With coverage:

```powershell
npm test -- --coverage --watchAll=false
```

---

## Documentation

| Document | Description |
|----------|-------------|
| [README.md](README.md) | This file – overview and quick run |
| [TECH_STACK.md](TECH_STACK.md) | Backend (C#) and frontend (React.js) stack |
| [GITHUB_SUBMISSION_GUIDE.md](GITHUB_SUBMISSION_GUIDE.md) | How to upload to GitHub (terminal) and how mentors can clone and run |
| [GITHUB_UPLOAD_ALTERNATIVES.md](GITHUB_UPLOAD_ALTERNATIVES.md) | **Upload without terminal:** GitHub Desktop or website upload (step-by-step) |
| [QUICK_START.md](QUICK_START.md) | Short backend/frontend commands |
| [BACKEND_RUN_GUIDE.md](BACKEND_RUN_GUIDE.md) | Detailed backend setup and run |
| [FRONTEND_RUN_GUIDE.md](FRONTEND_RUN_GUIDE.md) | Detailed frontend setup and run |
| [SONARQUBE_SETUP.md](SONARQUBE_SETUP.md) | SonarQube (C# and JavaScript) setup and analysis |

---

## Optional: SonarQube

The repo is ready for SonarQube analysis for both C# and JavaScript:

- **Backend:** `TaskManagement.API/run-sonar.ps1` (requires `dotnet-sonarscanner`).
- **Frontend:** `taskmanagement-frontend/run-sonar.ps1` (uses `npm run sonar` and `@sonar/scan`).

See [SONARQUBE_SETUP.md](SONARQUBE_SETUP.md) for server setup (e.g. Docker), rule configuration, and running analyses.

---

## Configuration

- **Backend:** Connection string and JWT settings are in `TaskManagement.API/appsettings.json`. Default database: SQL Server LocalDB (`(localdb)\mssqllocaldb`).
- **Frontend:** API base URL is configured in the frontend (e.g. `src/services/api.js`) to point to the backend (e.g. `http://localhost:5000`).

---

## License

This project is for educational/submission purposes. Use as required by your course or organization.
