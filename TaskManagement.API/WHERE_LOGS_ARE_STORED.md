# Where Are Logs Stored? (Files, Database, Cloud)

## Summary

| Option      | Currently used? | Where / How to check |
|------------|-----------------|----------------------|
| **Files**  | ✅ Yes          | Folder: `TaskManagement.API/logs/` |
| **Database** | ✅ Yes        | Table: `ApplicationLogs` in `TaskManagementDb` |
| **Cloud**  | ❌ No           | Not configured; can be added (see below) |

---

## 1. Logs in FILES ✅

**Location:** Inside your API project, in the **`logs`** folder.

**Full path (typical):**
```
C:\Users\syedb\Documents\TaskManagementSystem\TaskManagement.API\logs\
```

**Files you will see:**

| File name pattern | Contents |
|-------------------|----------|
| `TaskManagement.API-YYYYMMDD.txt` | All application logs (Information and above) for that day |
| `TaskManagement.API-errors-YYYYMMDD.txt` | Only Error-level (and above) logs for that day |

Example:  
- `TaskManagement.API-20260215.txt` → all logs for 15 Feb 2026  
- `TaskManagement.API-errors-20260215.txt` → only errors for 15 Feb 2026 (created only when an error is logged)

**How to check:**

1. Open File Explorer and go to your project folder.
2. Open the **`TaskManagement.API`** folder, then the **`logs`** folder.
3. Open any `TaskManagement.API-*.txt` file in a text editor to see log lines.

Or in PowerShell from the solution folder:
```powershell
cd TaskManagement.API
dir logs
notepad logs\TaskManagement.API-20260215.txt
```
(Replace the date with today’s date in `yyyyMMdd` format.)

**Config:** In `appsettings.json`, section `Serilog`:
- `LogPath` and `ErrorLogPath` (default: `"logs"`) control the folder. Path is relative to where the API runs (usually the `TaskManagement.API` folder).

---

## 2. Logs in DATABASE ✅

**Database:** Same as your app database: **TaskManagementDb** (from `ConnectionStrings:DefaultConnection`).

**Table:** **`ApplicationLogs`** (name can be changed via `Serilog:LogTableName` in `appsettings.json`).

Only **Warning** and **Error** (and above) log events are written to the database, not every Information message.

**How to check:**

**Option A – SQL Server Management Studio (SSMS)**  
1. Connect to: `(localdb)\mssqllocaldb`.  
2. Open database **TaskManagementDb**.  
3. Find table **dbo.ApplicationLogs**.  
4. Right-click → “Select Top 1000 Rows” to see recent log rows.

**Option B – Visual Studio**  
1. View → SQL Server Object Explorer.  
2. Expand `(localdb)\mssqllocaldb` → Databases → **TaskManagementDb** → Tables.  
3. Right-click **dbo.ApplicationLogs** → “View Data”.

**Option C – Command line (sqlcmd)**  
```powershell
sqlcmd -S "(localdb)\mssqllocaldb" -d TaskManagementDb -Q "SELECT TOP 20 Id, Message, Level, TimeStamp FROM ApplicationLogs ORDER BY TimeStamp DESC"
```

If the table doesn’t exist yet, it is created automatically the first time a Warning/Error is logged (when the app has run and produced such a log).

**Turn database logging off:**  
In `appsettings.json`, set:
```json
"Serilog": {
  "EnableDatabaseSink": false,
  ...
}
```

---

## 3. Logs in CLOUD ❌

**Currently:** Logs are **not** sent to any cloud application (e.g. Azure Application Insights, Seq, Datadog).

**To add cloud later:**  
You would add a Serilog “sink” for that provider (e.g. `Serilog.Sinks.ApplicationInsights`, `Serilog.Sinks.Seq`) in `Program.cs` and configure URL/API key in `appsettings.json`. See **LOGGING_STRATEGY.md** for the general approach.

---

## Quick checklist

- **Files:** Open `TaskManagement.API\logs\` and look at `TaskManagement.API-*.txt` (and `TaskManagement.API-errors-*.txt` when errors occur).  
- **Database:** In `TaskManagementDb`, open table **`ApplicationLogs`** in SSMS, Visual Studio, or sqlcmd.  
- **Cloud:** Not in use; would require adding and configuring a cloud sink.
