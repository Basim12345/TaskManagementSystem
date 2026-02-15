# 📋 Task Management System

A full-stack **Task Management** application with a **C# (ASP.NET Core 8)** backend and a **React.js (JavaScript)** frontend. It includes user authentication, CRUD tasks, real-time updates via SignalR, notifications, admin analytics, and optional SonarQube integration for code quality

## ✨ Features

- ✅ User Authentication & Authorization (JWT)
- ✅ Role-based Access (Admin/User)
- ✅ Real-time Updates with SignalR
- ✅ Task CRUD Operations
- ✅ Export Tasks (JSON/CSV)
- ✅ Import Tasks (JSON)
- ✅ Advanced Search & Filter
- ✅ Dashboard with Statistics
- ✅ Serilog Logging
- ✅ Global Exception Handling
- ✅ Unit Testing with xUnit

## 🛠️ Technologies

**Backend:**

- ASP.NET Core 8.0
- Entity Framework Core
- SQL Server
- SignalR
- Serilog
- xUnit
- JWT

**Frontend:**

- React 18
- SignalR Client
- Axios
- React Router
- Serilog
- All UI and client logic is in **React.js with JavaScript**

🔍 COMPLETE GUIDE: Clone & Test Repository

STEP 1: Create a Test Folder
STEP 2: Clone Your Repository
```bash
git clone https://github.com/Basim12345/TaskManagementSystem.git

**You should see:**
```
Cloning into 'TaskManagementSystem'...
remote: Counting objects: ...
remote: Compressing objects: ...
Receiving objects: 100%
done.

STEP 3: Verify All Files Are There
```bash
dir

**You should see:**
```
TaskManagement.API
TaskManagement.Tests
taskmanagement-frontend
TaskManagementSystem.sln
.gitignore
README.md

PART 1: TEST BACKEND
```bash
dotnet restore

**You should see:**

Restored C:\...\TaskManagement.API.csproj

STEP 6: Create Database
First, install EF tools if not already installed:
```bash
dotnet tool install --global dotnet-ef

Then create a database:
```bash
dotnet ef database update

**You should see:**

Build started...
Build succeeded.
Applying migration '..._InitialCreate'
Done.

STEP 7: Run Backend
```bash
dotnet run

**You should see:**
```
✓ Role created: Admin
✓ Role created: User
✓ Admin user created: admin@taskmanagement.com / Admin@123
✓ Regular user created: user@taskmanagement.com / User@123
✓ Database initialization completed
info: Now listening on: http://localhost:5000

STEP 8: Test Backend in Browser

Open a browser and go to:

http://localhost:5000/swagger

PART 2: TEST FRONTEND
STEP 10: Open NEW Terminal

STEP 12: Install Node Packages
```bash
npm install

**You should see:**
```
added 1500 packages in 45s

STEP 13: Start Frontend
```bash
npm start
```
**You should see:**
```
Compiled successfully!

You can now view taskmanagement-frontend in the browser.

  Local:            http://localhost:3000
 
```
The browser opens automatically to http://localhost:3000

PART 4: TEST UNIT TESTS

STEP 22: Open NEW Terminal
```bash
dotnet restore
dotnet test

## 🚀 Setup Instructions

### Prerequisites

- .NET 8.0 SDK
- Node.js (v20+)
- SQL Server Express

### Backend Setup

```bash
cd TaskManagement.API
dotnet restore
dotnet ef database update
dotnet run
- API: **http://localhost:5000**  
- Swagger: **http://localhost:5000/swagger**
- **SignalR hub:** http://localhost:5000/taskHub  
```

### Frontend Setup

```bash
cd taskmanagement-frontend
npm install
npm start
- App: **http://localhost:3000**
```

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

4. **Use the app**  

   Open **http://localhost:3000** in a browser. Register or log in, then create and manage tasks. The backend must be running for the frontend to work.

## 🔑 Demo Credentials

- **Admin:** admin@taskmanagement.com / Admin@123
- **User:** user@taskmanagement.com / User@123


## 📁 Project Structure
```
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


## 🧪 Running Tests
```bash
cd TaskManagement.Tests
dotnet test
```

## 👨‍💻 Author

[Syed Basim Ali]
FAST University - Fintech 
10 Pearls Internship Project

## 📝 License

This project was created as part of an internship assignment.
