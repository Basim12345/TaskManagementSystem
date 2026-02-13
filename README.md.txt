# 📋 Task Management System

Full-stack web application with real-time updates, advanced search, and export/import features.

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

**Frontend:**
- React 18
- SignalR Client
- Axios
- React Router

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
```

### Frontend Setup
```bash
cd taskmanagement-frontend
npm install
npm start
```

## 🔑 Demo Credentials

- **Admin:** admin@taskmanagement.com / Admin@123
- **User:** user@taskmanagement.com / User@123

## 📁 Project Structure
```
TaskManagementSystem/
├── TaskManagement.API/          # Backend
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── Data/
│   ├── Hubs/                   # SignalR
│   └── Middleware/
├── TaskManagement.Tests/        # Unit Tests
└── taskmanagement-frontend/     # Frontend
    └── src/
        ├── components/
        └── services/
```

## 🧪 Running Tests
```bash
cd TaskManagement.Tests
dotnet test
```

## 👨‍💻 Author

[Your Name]
FAST University - Fintech Student
10 Pearls Internship Project

## 📝 License

This project was created as part of an internship assignment.