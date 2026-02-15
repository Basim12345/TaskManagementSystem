import React from 'react';
import { Navigate, Outlet } from 'react-router-dom';

const AdminRoute = () => {
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    const isAdmin = user.Roles && user.Roles.includes('Admin');
    if (!isAdmin) return <Navigate to="/dashboard" replace />;
    return <Outlet />;
};

export default AdminRoute;
