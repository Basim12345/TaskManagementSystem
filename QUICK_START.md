# ⚡ Quick Start - Backend Commands

## 🎯 Essential Commands

### **Build Backend**
```powershell
cd TaskManagement.API
dotnet build
```

### **Run Backend**
```powershell
cd TaskManagement.API
dotnet run
```

### **Build + Run (One Command)**
```powershell
cd TaskManagement.API
dotnet run
```

---

## 🌐 Access Points

- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **SignalR Hub**: http://localhost:5000/taskHub

---

## 🛑 Stop Backend

Press `Ctrl + C` in the terminal

---

## ⚠️ Common Issues

**Port in use?** → Change port in `launchSettings.json`  
**Build errors?** → Run `dotnet clean` then `dotnet build`  
**Database error?** → Ensure SQL Server LocalDB is installed

---

For detailed guide, see `BACKEND_RUN_GUIDE.md`
