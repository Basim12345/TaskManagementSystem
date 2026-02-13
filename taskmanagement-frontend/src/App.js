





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
import './App.css';




function App() {
    return (
        <Router>

            <Routes>
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/dashboard" element={<PrivateRoute><Dashboard /></PrivateRoute>} />
                <Route path="/tasks" element={<PrivateRoute><TaskList /></PrivateRoute>} />
                <Route path="/tasks/:id" element={<PrivateRoute><TaskDetail /></PrivateRoute>} />
                <Route path="/tasks/new" element={<PrivateRoute><NewTask /></PrivateRoute>} />
                <Route path="/tasks/edit/:id" element={<PrivateRoute><NewTask /></PrivateRoute>} />
                <Route path="/profile" element={<PrivateRoute><UserProfile /></PrivateRoute>} />
                <Route path="/" element={<Navigate to="/login" />} />
            </Routes>
        </Router>
    );
}

export default App;