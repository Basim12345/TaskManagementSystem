# SonarQube Integration Guide

This project is set up for **SonarQube** to analyze code quality for both the **C# backend** and **JavaScript/React frontend**, with configurable rules for each language.

---

## What’s Included

| Component | Purpose |
|-----------|--------|
| **TaskManagement.API/sonar-project.properties** | C# project key, exclusions, encoding |
| **TaskManagement.API/run-sonar.ps1** | Run SonarQube analysis for the backend |
| **taskmanagement-frontend/sonar-project.properties** | JS/React project key, sources, exclusions, optional coverage |
| **taskmanagement-frontend/package.json** | `@sonar/scan` devDependency and `npm run sonar` script |
| **taskmanagement-frontend/run-sonar.ps1** | Run SonarQube analysis for the frontend |

---

## 1. Run SonarQube Server

You need a SonarQube server (local or cloud) before running any analysis.

### Option A: Docker (recommended for local)

**One-off container:**
```powershell
docker run -d --name sonarqube -p 9000:9000 sonarqube:lts-community
```

**Or using Docker Compose (from repo root):**
```powershell
docker-compose -f docker-compose.sonar.yml up -d
```

- First start can take 1–2 minutes.
- Open **http://localhost:9000**
- Default login: **admin** / **admin** (you’ll be asked to change the password).

### Option B: SonarCloud (hosted)

- Go to [https://sonarcloud.io](https://sonarcloud.io), sign in, create an organization and project.
- Use the project key and token they give you when running the scanners (see below).

### Option C: Existing SonarQube server

- Use your server URL (e.g. `https://sonar.mycompany.com`) and its token/project key in the commands below.

---

## 2. Configure Rules for C# and JavaScript

Rules are managed in the SonarQube UI. Backend (C#) and frontend (JavaScript) each have their own quality profile.

### Open Quality Profiles

1. Log in to SonarQube (e.g. http://localhost:9000).
2. Go to **Quality Gates** / **Quality Profiles** (or **Project** → **Quality Profiles** depending on version).
3. You’ll see profiles per language, e.g. **C#** and **JavaScript**.

### C# rules

1. Select the **C#** language.
2. Use the built-in **Sonar way** (or your custom C# profile).
3. To change rules: open the profile → **Rules** tab → **Activate More** / **Deactivate**.
4. Useful C# rule groups:
   - **Bugs** (e.g. S2259, S2583)
   - **Code Smells** (e.g. S1135, S107)
   - **Security** (e.g. S2077, S2068)
   - **Coverage** (if you add test coverage later)

### JavaScript rules

1. Select the **JavaScript** (or **JavaScript/TypeScript**) language.
2. Use **Sonar way** (or your custom JS profile).
3. Adjust rules from the **Rules** tab (e.g. **javascript:S2685**, **javascript:S1481**).
4. For React, ensure the **JavaScript** plugin is installed (default in SonarQube).

### Optional: One profile per project

- **Projects** → select **taskmanagement-api** or **taskmanagement-frontend** → **Quality Profile** and assign the profile you edited.

---

## 3. Install Scanners

### Backend (C#)

Install the .NET global tool (once per machine):

```powershell
dotnet tool install --global dotnet-sonarscanner
```

Check:

```powershell
dotnet sonarscanner /version
```

### Frontend (JavaScript/React)

From the repo root:

```powershell
cd taskmanagement-frontend
npm install
```

This installs `@sonar/scan` from `package.json` (devDependency). The `npm run sonar` script runs the scanner; no global install needed. Requires Node 18+.

---

## 4. Run Analysis

Use a **SonarQube server URL** and (if required) **token** from your server or SonarCloud.

### Backend (C#)

From the repo root:

```powershell
cd TaskManagement.API
.\run-sonar.ps1 -SonarHostUrl "http://localhost:9000"
```

Or with token (e.g. SonarCloud or secured SonarQube):

```powershell
dotnet sonarscanner begin /k:taskmanagement-api /n:"TaskManagement.API" /d:sonar.host.url=http://localhost:9000 /d:sonar.token=YOUR_TOKEN
dotnet build --no-incremental
dotnet sonarscanner end /d:sonar.host.url=http://localhost:9000 /d:sonar.token=YOUR_TOKEN
```

Then open the project **taskmanagement-api** in SonarQube.

### Frontend (JavaScript/React)

From the repo root:

```powershell
cd taskmanagement-frontend
.\run-sonar.ps1 -SonarHostUrl "http://localhost:9000"
```

Or with token:

```powershell
$env:SONAR_TOKEN = "YOUR_TOKEN"
npm run sonar -- -Dsonar.host.url=http://localhost:9000 -Dsonar.token=$env:SONAR_TOKEN
```

Then open the project **taskmanagement-frontend** in SonarQube.

### Optional: Coverage (frontend)

If you generate Jest coverage:

```powershell
npm test -- --coverage --watchAll=false
npm run sonar -- -Dsonar.host.url=http://localhost:9000
```

`sonar-project.properties` already points to `coverage/lcov.info` when present.

---

## 5. View Results

1. Open your SonarQube URL (e.g. http://localhost:9000).
2. **Projects** list shows **taskmanagement-api** and **taskmanagement-frontend** after each run.
3. Open a project to see:
   - Bugs, vulnerabilities, code smells
   - Duplications, complexity
   - Coverage (if provided)
   - Rule descriptions and how to fix issues

---

## 6. Summary: Where Rules Are Configured

- **C#**: SonarQube → Quality Profiles → **C#** → **Sonar way** (or your profile) → **Rules**.
- **JavaScript**: SonarQube → Quality Profiles → **JavaScript** → **Sonar way** (or your profile) → **Rules**.

Project-level keys and exclusions are in:

- **TaskManagement.API/sonar-project.properties** (C#)
- **taskmanagement-frontend/sonar-project.properties** (JavaScript/React)

Host URL and token are passed via scripts or command line so you can switch between local SonarQube and SonarCloud without changing the repo.
