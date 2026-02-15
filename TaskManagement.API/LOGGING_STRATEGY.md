# Logging Implementation Strategy

This document describes how logging is implemented in **TaskManagement.API** to meet the following requirements:

- Logging for each CRUD function with a clear implementation strategy
- Back-end exceptions logged separately from user-facing error messages
- Application maintains its own separate logs (file and optional database)
- Exceptions and error messages logged in the application
- Logs stored in **files**, **database**, and optionally **cloud** (configurable)

---

## 1. Where Logs Are Stored

| Destination | What is logged | Configuration |
|-------------|----------------|----------------|
| **Console** | All levels (Information and above) | Always on |
| **Application log file** | All levels | `Serilog:LogPath` (default: `logs/`), file: `TaskManagement.API-YYYYMMDD.txt` |
| **Errors-only log file** | Error and Fatal only | `Serilog:ErrorLogPath`, file: `TaskManagement.API-errors-YYYYMMDD.txt` |
| **SQL Server table** | Warning and above | `Serilog:EnableDatabaseSink`, `Serilog:LogTableName`, `ConnectionStrings:DefaultConnection` |
| **Cloud** | Optional | Add Serilog.Sinks.* (e.g. Seq, Azure Application Insights) in `Program.cs` and configure |

Application name is set via `Serilog:ApplicationName` (default: `TaskManagement.API`) so that this application’s logs are clearly separated from any other service.

---

## 2. CRUD Logging Strategy

For each CRUD operation we follow the same pattern:

1. **Controller**  
   - Log when the operation **starts** (e.g. `CRUD GetTask started. TaskId=..., UserId=...`).  
   - Log when the operation **completes** (e.g. `CRUD GetTask completed. TaskId=...`).  
   - Log **business failures** (e.g. not found, access denied) as **Warning** (e.g. `CRUD GetTask not found or denied. TaskId=...`).

2. **Service (TaskService)**  
   - Log **operation start** with key parameters (e.g. user, task id).  
   - Log **success** with result summary (e.g. count, task id).  
   - Log **business-rule failures** (not found, unauthorized) as **Warning**.  
   - Log **exceptions** as **Error**, including the exception object (message + stack trace).

Log levels:

- **Information**: Normal flow (start, success).
- **Warning**: Expected failures (not found, unauthorized, validation).
- **Error**: Unexpected exceptions (with full exception for back-end only).

---

## 3. Back-End vs User-Facing Messages

- **Back-end (logs only)**  
  - Full exception (message, stack trace, inner exceptions) is logged via `_logger.LogError(ex, ...)`.  
  - No exception details are ever sent to the client in the response.

- **User-facing (API response)**  
  - Controllers return **generic** messages only, e.g.:  
    - `"Task not found"`  
    - `"Failed to create task"`  
    - `"An error occurred while processing your request."`  
  - In **Development**, the global exception middleware may add `exception.Message` to the response for debugging.  
  - In **Production**, the client does **not** receive exception messages or stack traces.

So: **exceptions are logged in full on the server; user-facing messages are separate and safe.**

---

## 4. Separate Log Files (This Application Only)

- **General log**: `logs/TaskManagement.API-<date>.txt`  
  - All application logs (Information and above).  
  - Rolling by day, 30 days retained.

- **Errors-only**: `logs/TaskManagement.API-errors-<date>.txt`  
  - Only Error and Fatal.  
  - Rolling by day, 90 days retained.

Each microservice or app should point to its own `Serilog:ApplicationName` and paths so that each maintains its own separate logs.

---

## 5. Database Logging

- **Table**: Configurable via `Serilog:LogTableName` (default: `ApplicationLogs`).  
- **When**: Only if `Serilog:EnableDatabaseSink` is `true` and a valid connection string is provided.  
- **What**: Warning and above (warnings, errors, fatal).  
- **Creation**: Table is created automatically if it does not exist (`AutoCreateSqlTable: true`).

To disable database logging, set in `appsettings.json`:

```json
"Serilog": {
  "EnableDatabaseSink": false
}
```

---

## 6. Configuration Reference

**appsettings.json** (or environment-specific):

```json
{
  "Serilog": {
    "ApplicationName": "TaskManagement.API",
    "LogPath": "logs",
    "ErrorLogPath": "logs",
    "EnableDatabaseSink": true,
    "LogTableName": "ApplicationLogs"
  },
  "ConnectionStrings": {
    "DefaultConnection": "..."
  }
}
```

- **ApplicationName**: Used in log output and file names; keeps this app’s logs separate.  
- **LogPath / ErrorLogPath**: Folders for application and error log files.  
- **EnableDatabaseSink**: Turn database logging on/off.  
- **LogTableName**: Table name for log entries.

---

## 7. Adding Cloud or Other Sinks

To send logs to a cloud or external service (e.g. Seq, Azure Application Insights):

1. Add the corresponding Serilog sink NuGet package.  
2. In `Program.cs`, add another `.WriteTo.xxx(...)` to the `LoggerConfiguration` (after reading `builder.Configuration`).  
3. Add configuration keys (e.g. connection string or API key) to `appsettings.json` or environment variables, and read them in `Program.cs`.

Example (conceptual) for a hypothetical cloud sink:

```csharp
var cloudKey = builder.Configuration["Serilog:CloudSinkKey"];
if (!string.IsNullOrEmpty(cloudKey))
    loggerConfig = loggerConfig.WriteTo.YourCloudSink(cloudKey, ...);
```

Logs will then be stored in **files**, **database**, and **cloud** as configured.

---

## 8. Summary Checklist

- [x] Logging for each CRUD function (controller + service), with start/success/failure.  
- [x] Back-end exceptions logged in full; user-facing messages are generic only.  
- [x] This application maintains its own logs (application name + dedicated paths).  
- [x] Exceptions and errors logged in the application (Warning/Error with exception where applicable).  
- [x] Logs stored in **files** (general + errors-only) and **database** (optional); **cloud** can be added via extra sinks.
