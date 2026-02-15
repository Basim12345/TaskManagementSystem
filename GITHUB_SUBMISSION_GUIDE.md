# GitHub Submission Guide

This guide explains how to **upload** the Task Management System to GitHub and how **mentors** can **clone, open, and run** the full project (backend, frontend, and tests) on their system.

> **Having errors with the terminal?** Use a different approach with **no terminal required**: see **[GITHUB_UPLOAD_ALTERNATIVES.md](GITHUB_UPLOAD_ALTERNATIVES.md)** for step-by-step instructions using **GitHub Desktop** or **GitHub website upload**. Your mentors will still get the same repo and can run the code the same way.

---

## Part 1: Uploading Your Code to GitHub (For You) – Terminal Method

Follow these steps to put your entire project on GitHub in a proper, formal arrangement.

### Step 1: Prepare the Repository on Your Machine

1. **Open PowerShell or Terminal** and go to your project folder:
   ```powershell
   cd path\to\TaskManagementSystem
   ```
   (Use the actual path where your project lives, e.g. `C:\Users\YourName\Documents\TaskManagementSystem`.)

2. **Initialize Git** (only if the folder is not already a Git repo):
   ```powershell
   git init
   ```

3. **Check what will be committed** (optional):
   ```powershell
   git status
   ```
   You should see all your project files. The root `.gitignore` will exclude:
   - `TaskManagement.API/bin/`, `obj/`, `logs/`, `.vs/`
   - `taskmanagement-frontend/node_modules/`, `build/`, `coverage/`
   - Other build artifacts and local-only files.

### Step 2: Add All Project Files

```powershell
git add .
```

This adds:
- All backend code (C#) in `TaskManagement.API/`
- All frontend code (React.js) in `taskmanagement-frontend/`
- All documentation (README.md, guides, TECH_STACK, etc.)
- Configuration files (e.g. `package.json`, `*.csproj`, `appsettings.json`, `sonar-project.properties`)
- Unit test projects and test files
- `.gitignore`, `docker-compose.sonar.yml`, and other repo-level files

Files and folders listed in `.gitignore` (e.g. `node_modules`, `bin`, `obj`, `logs`) will **not** be added, which is correct.

### Step 3: Create the First Commit

```powershell
git commit -m "Initial submission: Task Management System - Backend (C#), Frontend (React.js), docs and run guides"
```

You can change the message to match your assignment (e.g. include your name or project title).

### Step 4: Create a Repository on GitHub

1. Go to [https://github.com](https://github.com) and sign in.
2. Click **“+”** (top right) → **“New repository”**.
3. Fill in:
   - **Repository name:** e.g. `TaskManagementSystem` (or as required by your course).
   - **Description (optional):** e.g. “Full-stack Task Management – C# backend, React.js frontend”.
   - **Public** (unless your mentor expects private).
   - Do **not** check “Add a README”, “Add .gitignore”, or “Add a license” (you already have these in your project).
4. Click **“Create repository”**.

### Step 5: Connect Your Local Repo and Push

GitHub will show commands; use these (replace `YOUR_USERNAME` and `TaskManagementSystem` if you used different names):

```powershell
git remote add origin https://github.com/YOUR_USERNAME/TaskManagementSystem.git
git branch -M main
git push -u origin main
```

If GitHub shows **SSH** URL (e.g. `git@github.com:...`) and you use SSH keys, you can use that instead of `https://...`.

- **First push:** You may be asked to sign in (browser or credential manager).
- **If you already had a different branch name** (e.g. `master`), you can use:
  ```powershell
  git push -u origin master
  ```
  and optionally rename to `main` later.

### Step 6: Verify the Upload

1. Refresh your GitHub repository page.
2. Confirm you see:
   - **README.md** (project overview and how to run).
   - **TaskManagement.API/** (backend C# code).
   - **taskmanagement-frontend/** (frontend React code).
   - **Documentation:** TECH_STACK.md, QUICK_START.md, BACKEND_RUN_GUIDE.md, FRONTEND_RUN_GUIDE.md, GITHUB_SUBMISSION_GUIDE.md, SONARQUBE_SETUP.md.
   - **.gitignore** at the root.
3. Optionally add a **short description** and **topics** (e.g. `csharp`, `react`, `aspnet-core`, `task-management`) on the repo page.

---

## Part 2: For Mentors – How to Open and Run the Project

This section is for reviewers/mentors who need to access and run the code on their system.

### What Is in This Repository

- **Backend:** C# (ASP.NET Core 8) – REST API, JWT auth, SignalR, Entity Framework Core, SQL Server.
- **Frontend:** React.js (JavaScript) – SPA with tasks, dashboard, notifications, admin analytics.
- **Tests:** Backend (e.g. `dotnet test`), Frontend (e.g. `npm test`).
- **Docs:** README, run guides, tech stack, SonarQube setup.

### Prerequisites (Mentors)

- **.NET 8 SDK** – [Download](https://dotnet.microsoft.com/download/dotnet/8.0)  
  Check: `dotnet --version`
- **SQL Server LocalDB** (or full SQL Server) – often installed with Visual Studio, or [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- **Node.js** (v16 or higher) – [Download](https://nodejs.org/)  
  Check: `node --version`, `npm --version`
- **Git** – to clone the repo

### Step 1: Clone the Repository

```powershell
git clone https://github.com/STUDENT_USERNAME/TaskManagementSystem.git
cd TaskManagementSystem
```

(Replace `STUDENT_USERNAME` with the actual GitHub username.)

### Step 2: Run the Backend (C#)

Open a terminal in the **project root** (the folder that contains `TaskManagement.API` and `taskmanagement-frontend`):

```powershell
cd TaskManagement.API
dotnet restore
dotnet build
dotnet run
```

- **API:** http://localhost:5000  
- **Swagger:** http://localhost:5000/swagger  

Leave this terminal running. The backend uses SQL Server LocalDB by default (connection string in `appsettings.json`). If the database does not exist, the app will create it (migrations applied on first run where applicable).

### Step 3: Run the Frontend (React.js)

Open a **second** terminal. From the project root:

```powershell
cd taskmanagement-frontend
npm install
npm start
```

- **App:** http://localhost:3000  

The frontend is configured to call the backend at `http://localhost:5000`. Ensure the backend is running first.

### Step 4: Run Tests (Optional)

**Backend tests:**

```powershell
cd TaskManagement.API
dotnet test
```

**Frontend tests:**

```powershell
cd taskmanagement-frontend
npm test -- --watchAll=false
```

With coverage:

```powershell
npm test -- --coverage --watchAll=false
```

### Step 5: Use the Application

1. Open **http://localhost:3000** in a browser.
2. Register a new user or log in.
3. Create, edit, and delete tasks; use the dashboard and notifications.
4. If the project has an Admin role, log in as admin to access analytics (e.g. `/admin/analytics`).

### Where to Find Things

| What | Where |
|------|--------|
| Backend entry point | `TaskManagement.API/Program.cs` |
| API controllers | `TaskManagement.API/Controllers/` |
| Frontend app entry | `taskmanagement-frontend/src/App.js` |
| API base URL (frontend) | `taskmanagement-frontend/src/services/api.js` |
| Quick run commands | `README.md`, `QUICK_START.md` |
| Detailed run instructions | `BACKEND_RUN_GUIDE.md`, `FRONTEND_RUN_GUIDE.md` |
| Tech stack | `TECH_STACK.md` |

### Troubleshooting (Mentors)

- **Port 5000 or 3000 in use:** Change backend port in `TaskManagement.API/Properties/launchSettings.json`; frontend will offer the next free port when running `npm start`.
- **Database connection errors:** Ensure SQL Server LocalDB (or SQL Server) is installed and the connection string in `TaskManagement.API/appsettings.json` matches your environment.
- **Frontend cannot reach API:** Confirm backend is running at http://localhost:5000 and that `api.js` (or env) points to that URL.
- **npm install fails:** Use Node 16+ and run `npm install` inside `taskmanagement-frontend` again; check for corporate proxy/firewall if needed.

---

## Summary Checklist (For You – Before Submitting)

- [ ] Root **.gitignore** is present (so `bin/`, `obj/`, `node_modules/`, `logs/` are not pushed).
- [ ] **README.md** is at the root and describes the project and how to run it.
- [ ] **Backend** code is under `TaskManagement.API/` (C#).
- [ ] **Frontend** code is under `taskmanagement-frontend/` (React.js).
- [ ] **Documentation** (RUN guides, QUICK_START, TECH_STACK, this guide) is included.
- [ ] You have run `git add .` and `git commit` and pushed to GitHub.
- [ ] On GitHub, the structure looks clear and mentors can see README, backend, frontend, and docs in one place.

Once this is done, you can share the repository link with your mentors so they can clone and run the entire codebase easily.
