# GitHub Upload – Alternative Methods (No Terminal Required)

If you are facing errors using the terminal (PowerShell/Command Prompt) to push to GitHub, use one of these **step-by-step** methods instead. Both produce a proper, formal repository that mentors can clone and run easily.

---

## Choose Your Method

| Method | Best for | What you need |
|--------|----------|----------------|
| **A. GitHub Desktop** | Easiest; handles Git for you | [GitHub Desktop](https://desktop.github.com/) (free) |
| **B. GitHub Website Upload** | No extra software; upload from browser | Only a browser and your project folder |

---

# Method A: GitHub Desktop (Recommended)

GitHub Desktop is a free app that does Git (add, commit, push) for you with a simple interface. No terminal commands needed.

### Step 1: Install GitHub Desktop

1. Go to **https://desktop.github.com/**
2. Click **Download for Windows** and run the installer.
3. Open **GitHub Desktop** and sign in to your GitHub account (File → Options → Accounts → Sign in to GitHub).

### Step 2: Add Your Project as a Repository

1. In GitHub Desktop: **File** → **Add local repository**.
2. Click **Choose...** and select your **TaskManagementSystem** folder (the one that contains `TaskManagement.API` and `taskmanagement-frontend`).
3. If you see **“This directory does not appear to be a Git repository”**:
   - Click **create a repository**.
   - **Name:** leave as `TaskManagementSystem` (or match the folder name).
   - **Local path:** should already point to your project folder.
   - **Git ignore:** choose **Other** and leave the box empty (you already have a root `.gitignore`).
   - **License:** None.
   - Click **Create repository**.

### Step 3: Check What Will Be Uploaded

1. In the left sidebar, you’ll see a list of **changed files**.
2. You should see:
   - All files under `TaskManagement.API/` (except `bin/`, `obj/`, `logs/`, `.vs/` if `.gitignore` is correct).
   - All files under `taskmanagement-frontend/` (except `node_modules/`, `build/`).
   - Root files: `README.md`, `.gitignore`, `TECH_STACK.md`, run guides, etc.
3. If you see **node_modules** or **bin/obj** in the list, your root `.gitignore` may not be in the folder you selected. Make sure you selected the **root** folder that contains both `TaskManagement.API` and `taskmanagement-frontend`, and that a file named `.gitignore` is in that root folder.

### Step 4: Make the First Commit

1. At the bottom left, in **Summary (required)**, type:
   ```
   Initial submission: Task Management System - Backend (C#), Frontend (React.js), docs and run guides
   ```
2. Optionally add a **Description** (e.g. “Full-stack task app for mentor review”).
3. Click **Commit to main** (or **Commit to master**).

### Step 5: Publish to GitHub

1. After the commit, click **Publish repository** (top bar).
2. **Name:** `TaskManagementSystem` (or your preferred repo name).
3. **Description (optional):** e.g. “Full-stack Task Management – C# backend, React.js frontend”.
4. **Keep this code private:** uncheck if you want the repo **public** for mentors.
5. Click **Publish repository**.
6. Wait until the progress finishes. Your code is now on GitHub.

### Step 6: Verify and Share

1. Click **View on GitHub** (or open **https://github.com/YOUR_USERNAME/TaskManagementSystem**).
2. Confirm you see:
   - **README.md**
   - **TaskManagement.API/** (backend)
   - **taskmanagement-frontend/** (frontend)
   - **.gitignore** and all the guide files (TECH_STACK.md, QUICK_START.md, etc.).
3. Share the repository link with your mentors.

---

# Method B: GitHub Website Upload (Browser Only)

You create an empty repo on GitHub, then upload your project **files and folders** through the website. No Git or terminal needed on your PC.

**Important:** The website cannot use your `.gitignore` to skip folders. So you must **exclude** large folders (`node_modules`, `bin`, `obj`, `logs`, `.vs`) before uploading, or the upload may be slow or fail.

### Step 1: Prepare a “Clean” Copy of Your Project (Exclude Big Folders)

1. In File Explorer, go to your project folder (e.g. `C:\Users\YourName\Documents\TaskManagementSystem`).
2. **Copy** the entire **TaskManagementSystem** folder and paste it on your Desktop (or another location). Rename the copy to **TaskManagementSystem_Upload**.
3. Inside **TaskManagementSystem_Upload**, **delete** these folders so they are not uploaded:
   - **taskmanagement-frontend\node_modules** (delete the whole `node_modules` folder)
   - **TaskManagement.API\bin**
   - **TaskManagement.API\obj**
   - **TaskManagement.API\logs**
   - **TaskManagement.API\.vs** (if it exists)
4. Keep everything else: all `.cs` files, `src/`, `public/`, `package.json`, `README.md`, `.gitignore`, all docs, etc.

### Step 2: Create a New Repository on GitHub

1. Go to **https://github.com** and sign in.
2. Click the **+** (top right) → **New repository**.
3. **Repository name:** `TaskManagementSystem`.
4. **Description (optional):** e.g. “Full-stack Task Management – C# backend, React.js frontend”.
5. Choose **Public**.
6. **Do not** check “Add a README file”, “Add .gitignore”, or “Add a license”.
7. Click **Create repository**.

### Step 3: Upload Root Files First

1. On the new empty repo page, click **“uploading an existing file”** (or **Add file** → **Upload files**).
2. Open your **TaskManagementSystem_Upload** folder in File Explorer.
3. **Select these items** (in the root of TaskManagementSystem_Upload):
   - **README.md**
   - **.gitignore**
   - **TECH_STACK.md**
   - **QUICK_START.md**
   - **BACKEND_RUN_GUIDE.md**
   - **FRONTEND_RUN_GUIDE.md**
   - **FRONTEND_QUICK_START.md**
   - **GITHUB_SUBMISSION_GUIDE.md**
   - **GITHUB_UPLOAD_ALTERNATIVES.md**
   - **SONARQUBE_SETUP.md**
   - **docker-compose.sonar.yml** (if present)
4. Drag them into the browser upload area (or use “choose your files” and select them).
5. **Commit message:** e.g. “Add README and documentation”.
6. Click **Commit changes**.

### Step 4: Upload the Backend Folder (TaskManagement.API)

1. Click **Add file** → **Upload files**.
2. In File Explorer, open **TaskManagementSystem_Upload\TaskManagement.API**.
3. **Select all** files and folders inside `TaskManagement.API` (Controllers, Services, Models, Data, Hubs, Middleware, Migrations, Program.cs, appsettings.json, .csproj, etc.). Do **not** include `bin`, `obj`, `logs`, `.vs` (you already removed them in Step 1).
4. Drag them into the browser.
5. In the **“Add files to…”** box at the top, type: **TaskManagement.API/** so that everything goes into a folder named `TaskManagement.API` (GitHub will create it when you type the path).
6. Commit message: e.g. “Add backend (C#)”.
7. Click **Commit changes**.

### Step 5: Upload the Frontend Folder (taskmanagement-frontend)

1. Click **Add file** → **Upload files**.
2. Open **TaskManagementSystem_Upload\taskmanagement-frontend**.
3. **Select all** contents (e.g. `public/`, `src/`, `package.json`, `package-lock.json` if present, `.gitignore`, `sonar-project.properties`, `run-sonar.ps1`, etc.). Do **not** include `node_modules` (you already deleted it).
4. Drag them into the browser.
5. In the **“Add files to…”** box, type: **taskmanagement-frontend/** so that everything goes into a folder named `taskmanagement-frontend`.
6. Commit message: e.g. “Add frontend (React.js)”.
7. Click **Commit changes**.

### Step 6: Verify and Share

1. Refresh the repository page. You should see:
   - **README.md** and all documentation at the root.
   - **TaskManagement.API/** with all backend code.
   - **taskmanagement-frontend/** with all frontend code (no `node_modules`).
2. Share the repository link with your mentors. They will run `npm install` inside `taskmanagement-frontend` when they clone, so `node_modules` is recreated on their side.

---

# What Mentors Will See and How They Run It

No matter which method you used (terminal, GitHub Desktop, or website upload), the repository should look like this:

```
TaskManagementSystem/
├── README.md
├── .gitignore
├── TECH_STACK.md
├── QUICK_START.md
├── BACKEND_RUN_GUIDE.md
├── FRONTEND_RUN_GUIDE.md
├── GITHUB_SUBMISSION_GUIDE.md
├── GITHUB_UPLOAD_ALTERNATIVES.md
├── SONARQUBE_SETUP.md
├── docker-compose.sonar.yml
├── TaskManagement.API/          ← Backend (C#)
└── taskmanagement-frontend/     ← Frontend (React.js)
```

**Mentors can:**

1. **Clone** the repo (or download ZIP from GitHub).
2. **Backend:** Open terminal → `cd TaskManagement.API` → `dotnet restore` → `dotnet build` → `dotnet run`.
3. **Frontend:** Open another terminal → `cd taskmanagement-frontend` → `npm install` → `npm start`.
4. Use **README.md** and **QUICK_START.md** (or **GITHUB_SUBMISSION_GUIDE.md** Part 2) for full run and test instructions.

---

# If You Prefer to Fix Terminal Errors Instead

Common issues and fixes:

| Error or issue | What to do |
|----------------|------------|
| **`git` is not recognized** | Install [Git for Windows](https://git-scm.com/download/win). Restart the terminal, then try again. |
| **Authentication failed / 403** | Use a [Personal Access Token](https://github.com/settings/tokens) instead of password: when Git asks for password, paste the token. Or sign in via browser when prompted. |
| **`git push` asks for username/password** | Same as above: create a token at GitHub → Settings → Developer settings → Personal access tokens, and use it as the password. |
| **“failed to push some refs” / “rejected”** | If the repo on GitHub has a README or other file you didn’t have locally: run `git pull origin main --rebase`, then `git push -u origin main`. |
| **“branch ‘main’ doesn’t exist”** | Run `git branch -M main` then `git push -u origin main`. If your default branch is `master`, use `git push -u origin master` instead. |
| **PowerShell: `&&` not recognized** | Use `;` instead of `&&`, or run one command per line. Example: `cd TaskManagement.API; dotnet run`. |

If you tell me the **exact error message** you see in the terminal, I can give you a precise fix. Otherwise, **Method A (GitHub Desktop)** is the most reliable way to upload without using the terminal.
