# ⚡ Quick Start - Frontend Commands

## 🎯 Essential Commands

### **First Time Setup**
```powershell
cd taskmanagement-frontend
npm install
npm start
```

### **Run Frontend (After Setup)**
```powershell
cd taskmanagement-frontend
npm start
```

### **Build for Production**
```powershell
cd taskmanagement-frontend
npm run build
```

---

## 🌐 Access Points

- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000/api (must be running!)

---

## ⚠️ Important Notes

1. **Backend must be running first!** Start backend before frontend
2. **First time?** Run `npm install` before `npm start`
3. **Port conflict?** App will automatically use next available port

---

## 🛑 Stop Frontend

Press `Ctrl + C` in the terminal

---

## ⚠️ Common Issues

**npm not found?** → Install Node.js from https://nodejs.org/  
**Port 3000 in use?** → App will use next available port automatically  
**API errors?** → Ensure backend is running on port 5000  
**Module errors?** → Run `npm install` again

---

## 🚀 Full Setup (Both Backend + Frontend)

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

---

For detailed guide, see `FRONTEND_RUN_GUIDE.md`
