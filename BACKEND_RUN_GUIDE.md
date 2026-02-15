# Backend Build and Run Guide

## 📋 Prerequisites

Before running the backend, ensure you have:
- ✅ **.NET 8.0 SDK** installed (check with `dotnet --version`)
- ✅ **SQL Server LocalDB** installed (comes with Visual Studio or install separately)
- ✅ **Visual Studio** or **VS Code** (optional, for editing)

---

## 🚀 Quick Start Commands

### **Option 1: Build and Run (Recommended)**

Open **PowerShell** or **Command Prompt** and run:

```powershell
# Navigate to the backend project folder
cd TaskManagement.API

# Build the project
dotnet build

# Run the backend
dotnet run
```

### **Option 2: Build Only**

```powershell
cd TaskManagement.API
dotnet build
```

### **Option 3: Run Without Building First**

```powershell
cd TaskManagement.API
dotnet run
```
*(This will automatically build if needed)*

---

## 📝 Step-by-Step Guide

### **Step 1: Open Terminal**

- **Windows**: Press `Win + X` → Select "Windows PowerShell" or "Terminal"
- **VS Code**: Press `` Ctrl + ` `` (backtick) to open integrated terminal

### **Step 2: Navigate to Backend Folder**

```powershell
cd C:\Users\syedb\Documents\TaskManagementSystem\TaskManagement.API
```

Or if you're already in the project root:
```powershell
cd TaskManagement.API
```

### **Step 3: Build the Project**

```powershell
dotnet build
```

**Expected Output:**
```
Build succeeded.
    0 Error(s)
    1 Warning(s)  (This warning is harmless - from test SDK)
```

### **Step 4: Run the Backend**

```powershell
dotnet run
```

**Expected Output:**
```
info: TaskManagement.API.Program[0]
      Starting Task Management API with SignalR
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### **Step 5: Verify Backend is Running**

1. **Swagger UI** (API Documentation):
   - Open browser: `http://localhost:5000/swagger`
   - You should see the API documentation interface

2. **Health Check**:
   - The terminal should show: `Now listening on: http://localhost:5000`

---

## 🔧 Configuration Details

### **Backend URL:**
- **API Base URL**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`
- **SignalR Hub**: `http://localhost:5000/taskHub`

### **Database:**
- **Type**: SQL Server LocalDB
- **Database Name**: `TaskManagementDb`
- **Connection String**: Configured in `appsettings.json`
- **Auto-Initialization**: Database is created automatically on first run

### **JWT Settings:**
- Configured in `appsettings.json`
- Used for authentication tokens

---

## 🛠️ Troubleshooting

### **Issue 1: "dotnet command not found"**
**Solution**: Install .NET SDK from https://dotnet.microsoft.com/download

### **Issue 2: "Build failed with errors"**
**Solution**: 
```powershell
# Clean and rebuild
dotnet clean
dotnet build
```

### **Issue 3: "Port 5000 is already in use"**
**Solution**: 
- Stop the process using port 5000, or
- Change the port in `launchSettings.json`:
  ```json
  "applicationUrl": "http://localhost:5001"
  ```

### **Issue 4: "Cannot connect to database"**
**Solution**: 
- Ensure SQL Server LocalDB is installed
- Check if LocalDB is running:
  ```powershell
  sqllocaldb info
  sqllocaldb start MSSQLLocalDB
  ```

### **Issue 5: "Database initialization failed"**
**Solution**: 
- The database will be created automatically on first run
- Check `appsettings.json` for correct connection string
- Ensure you have permissions to create databases

---

## 📊 Useful Commands

### **Clean Build Artifacts**
```powershell
dotnet clean
```

### **Restore NuGet Packages**
```powershell
dotnet restore
```

### **Watch Mode (Auto-reload on changes)**
```powershell
dotnet watch run
```

### **Run in Production Mode**
```powershell
dotnet run --environment Production
```

### **Check .NET Version**
```powershell
dotnet --version
```

### **List All Projects**
```powershell
dotnet sln list
```

---

## 🎯 Running Backend + Frontend Together

### **Terminal 1 - Backend:**
```powershell
cd TaskManagement.API
dotnet run
```

### **Terminal 2 - Frontend:**
```powershell
cd taskmanagement-frontend
npm start
```

**Note**: Keep both terminals open while developing!

---

## ✅ Verification Checklist

After running `dotnet run`, verify:

- [ ] Terminal shows: `Now listening on: http://localhost:5000`
- [ ] No error messages in terminal
- [ ] Swagger UI opens at `http://localhost:5000/swagger`
- [ ] Database is created (check SQL Server Object Explorer in Visual Studio)
- [ ] Logs show: `Database initialized successfully`

---

## 🛑 Stopping the Backend

Press `Ctrl + C` in the terminal where the backend is running.

---

## 📚 Additional Resources

- **.NET Documentation**: https://docs.microsoft.com/dotnet
- **ASP.NET Core**: https://docs.microsoft.com/aspnet/core
- **Entity Framework**: https://docs.microsoft.com/ef/core

---

## 💡 Tips

1. **Use `dotnet watch run`** for automatic reloading during development
2. **Check logs** in the `logs/` folder for detailed error information
3. **Use Swagger UI** to test API endpoints directly
4. **Keep terminal open** - closing it stops the backend

---

**Happy Coding! 🚀**
