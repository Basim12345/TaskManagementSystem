# Frontend Build and Run Guide

## 📋 Prerequisites

Before running the frontend, ensure you have:
- ✅ **Node.js** (v14 or higher recommended) - Check with `node --version`
- ✅ **npm** (comes with Node.js) - Check with `npm --version`
- ✅ **Backend API running** on `http://localhost:5000` (see `BACKEND_RUN_GUIDE.md`)

---

## 🚀 Quick Start Commands

### **Option 1: Install Dependencies + Run (First Time)**

```powershell
# Navigate to the frontend folder
cd taskmanagement-frontend

# Install dependencies (only needed first time or after package.json changes)
npm install

# Start the development server
npm start
```

### **Option 2: Run Only (After Dependencies Installed)**

```powershell
cd taskmanagement-frontend
npm start
```

### **Option 3: Build for Production**

```powershell
cd taskmanagement-frontend
npm run build
```

---

## 📝 Step-by-Step Guide

### **Step 1: Open Terminal**

- **Windows**: Press `Win + X` → Select "Windows PowerShell" or "Terminal"
- **VS Code**: Press `` Ctrl + ` `` (backtick) to open integrated terminal

### **Step 2: Navigate to Frontend Folder**

```powershell
cd C:\Users\syedb\Documents\TaskManagementSystem\taskmanagement-frontend
```

Or if you're already in the project root:
```powershell
cd taskmanagement-frontend
```

### **Step 3: Install Dependencies (First Time Only)**

```powershell
npm install
```

**Expected Output:**
```
added 1234 packages in 2m
```

**Note**: This step is only needed:
- First time setting up the project
- After adding new dependencies to `package.json`
- After deleting `node_modules` folder

### **Step 4: Start the Frontend**

```powershell
npm start
```

**Expected Output:**
```
Compiled successfully!

You can now view taskmanagement-frontend in the browser.

  Local:            http://localhost:3000
  On Your Network:  http://192.168.x.x:3000

Note that the development build is not optimized.
To create a production build, use npm run build.
```

### **Step 5: Verify Frontend is Running**

1. **Browser Opens Automatically**: The app should open at `http://localhost:3000`
2. **Manual Access**: Open `http://localhost:3000` in your browser
3. **Check Console**: Open browser DevTools (F12) to see any errors

---

## 🔧 Configuration Details

### **Frontend URL:**
- **Development Server**: `http://localhost:3000`
- **Default Port**: `3000` (will use next available if 3000 is busy)

### **Backend API Connection:**
- **API Base URL**: `http://localhost:5000/api` (configured in `src/services/api.js`)
- **SignalR Hub**: `http://localhost:5000/taskHub`

### **Important**: 
The backend **MUST** be running before starting the frontend, otherwise API calls will fail!

---

## 🛠️ Troubleshooting

### **Issue 1: "npm command not found"**
**Solution**: Install Node.js from https://nodejs.org/

### **Issue 2: "Port 3000 is already in use"**
**Solution**: 
- The app will automatically try the next available port (3001, 3002, etc.)
- Or stop the process using port 3000:
  ```powershell
  # Windows PowerShell
  netstat -ano | findstr :3000
  taskkill /PID <PID> /F
  ```

### **Issue 3: "Module not found" or "Cannot find module"**
**Solution**: 
```powershell
# Delete node_modules and package-lock.json, then reinstall
rm -r node_modules
rm package-lock.json
npm install
```

### **Issue 4: "Network Error" or "Cannot connect to API"**
**Solution**: 
- Ensure backend is running on `http://localhost:5000`
- Check backend terminal for errors
- Verify API URL in `src/services/api.js` matches your backend port
- Check CORS settings in backend `Program.cs`

### **Issue 5: "npm install" takes too long or fails**
**Solution**: 
- Check internet connection
- Try clearing npm cache:
  ```powershell
  npm cache clean --force
  npm install
  ```
- Use yarn instead (if installed):
  ```powershell
  yarn install
  yarn start
  ```

### **Issue 6: "EADDRINUSE: address already in use"**
**Solution**: 
- Another process is using port 3000
- Kill the process or use a different port:
  ```powershell
  # Set PORT environment variable
  $env:PORT=3001
  npm start
  ```

### **Issue 7: "Failed to compile" errors**
**Solution**: 
- Check browser console (F12) for specific errors
- Check terminal for compilation errors
- Ensure all dependencies are installed: `npm install`
- Try clearing cache:
  ```powershell
  npm start -- --reset-cache
  ```

---

## 📊 Useful Commands

### **Install Dependencies**
```powershell
npm install
```

### **Start Development Server**
```powershell
npm start
```

### **Build for Production**
```powershell
npm run build
```
*(Creates optimized build in `build/` folder)*

### **Run Tests**
```powershell
npm test
```

### **Check Node Version**
```powershell
node --version
```

### **Check npm Version**
```powershell
npm --version
```

### **Clear npm Cache**
```powershell
npm cache clean --force
```

### **Start with Cache Reset**
```powershell
npm start -- --reset-cache
```

### **Start on Different Port**
```powershell
# Windows PowerShell
$env:PORT=3001
npm start

# Or create .env file with: PORT=3001
```

---

## 🎯 Running Frontend + Backend Together

### **Terminal 1 - Backend:**
```powershell
cd TaskManagement.API
dotnet run
```
*(Keep this running - API should be at http://localhost:5000)*

### **Terminal 2 - Frontend:**
```powershell
cd taskmanagement-frontend
npm start
```
*(Keep this running - Frontend will be at http://localhost:3000)*

**Important**: 
- Start **backend first**, then frontend
- Keep **both terminals open** while developing
- Frontend will automatically reload when you save changes

---

## ✅ Verification Checklist

After running `npm start`, verify:

- [ ] Terminal shows: `Compiled successfully!`
- [ ] Browser opens automatically at `http://localhost:3000`
- [ ] No error messages in terminal
- [ ] No errors in browser console (F12)
- [ ] Backend is running on `http://localhost:5000`
- [ ] Can see the login/register page or dashboard
- [ ] API calls work (check Network tab in DevTools)

---

## 🛑 Stopping the Frontend

Press `Ctrl + C` in the terminal where the frontend is running.

---

## 📦 Production Build

### **Build for Production:**
```powershell
cd taskmanagement-frontend
npm run build
```

This creates an optimized production build in the `build/` folder.

### **Serve Production Build Locally:**
```powershell
# Install serve globally (one time)
npm install -g serve

# Serve the build
serve -s build
```

---

## 🔍 Development Tips

1. **Hot Reload**: Changes to code automatically refresh the browser
2. **Browser DevTools**: Press `F12` to open developer tools
3. **Network Tab**: Check API calls in DevTools → Network tab
4. **Console Tab**: Check for JavaScript errors
5. **React DevTools**: Install React DevTools browser extension for debugging

---

## 📚 Additional Resources

- **React Documentation**: https://react.dev
- **Create React App**: https://create-react-app.dev
- **npm Documentation**: https://docs.npmjs.com
- **Node.js Documentation**: https://nodejs.org/docs

---

## 💡 Tips

1. **Keep backend running** - Frontend needs the API to function
2. **Check browser console** - Most errors show up there
3. **Use React DevTools** - Helps debug component state
4. **Clear browser cache** - If seeing old code, clear cache (Ctrl+Shift+Delete)
5. **Check Network tab** - Verify API calls are successful

---

## 🚨 Common Errors and Solutions

### **"Cannot GET /"**
- Frontend is running but route not found
- Check React Router configuration
- Ensure you're accessing correct routes

### **"401 Unauthorized"**
- JWT token expired or missing
- Log out and log back in
- Check token in localStorage (DevTools → Application → Local Storage)

### **"CORS Error"**
- Backend CORS not configured correctly
- Check `Program.cs` CORS settings
- Ensure backend allows `http://localhost:3000`

### **"SignalR Connection Failed"**
- Backend SignalR hub not running
- Check backend logs
- Verify SignalR hub URL in `api.js`

---

**Happy Coding! 🚀**
