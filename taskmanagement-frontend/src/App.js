import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Login from './components/Auth/Login';
import Register from './components/Auth/Register';
import Dashboard from './components/Dashboard/Dashboard';
import TaskList from './components/Tasks/TaskList';
import TaskDetail from './components/Tasks/TaskDetail';
import NewTask from './components/Tasks/NewTask';
import UserProfile from './components/User/UserProfile';
import PrivateRoute from './components/Auth/PrivateRoute';
import PrivateLayout from './components/Layout/PrivateLayout';
import AdminRoute from './components/Auth/AdminRoute';
import AdminAnalytics from './components/Admin/AdminAnalytics';
import AdminUsers from './components/Admin/AdminUsers';
import { ThemeProvider } from './context/ThemeContext';
import './App.css';

function App() {
    return (
        <ThemeProvider>
        <Router>
            <Routes>
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/" element={<PrivateRoute />}>
                    <Route index element={<Navigate to="/dashboard" replace />} />
                    <Route element={<PrivateLayout />}>
                        <Route path="dashboard" element={<Dashboard />} />
                        <Route path="tasks" element={<TaskList />} />
                        <Route path="tasks/new" element={<NewTask />} />
                        <Route path="tasks/edit/:id" element={<NewTask />} />
                        <Route path="tasks/:id" element={<TaskDetail />} />
                        <Route path="profile" element={<UserProfile />} />
                        <Route path="admin" element={<AdminRoute />}>
                            <Route index element={<Navigate to="/admin/analytics" replace />} />
                            <Route path="analytics" element={<AdminAnalytics />} />
                            <Route path="users" element={<AdminUsers />} />
                        </Route>
                    </Route>
                </Route>
                <Route path="*" element={<Navigate to="/login" replace />} />
            </Routes>
        </Router>
        </ThemeProvider>
    );
}

export default App;