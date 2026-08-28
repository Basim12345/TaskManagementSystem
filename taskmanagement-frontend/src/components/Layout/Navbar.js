import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { stopSignalR } from '../../services/api';
import NotificationIcon from '../Notifications/NotificationIcon';
import ThemeToggle from './ThemeToggle';
import './Navbar.css';

const Navbar = () => {
    const navigate = useNavigate();
    const user = JSON.parse(localStorage.getItem('user') || '{}');

    const handleLogout = () => {
        stopSignalR();
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        navigate('/login');
    };

    return (
        <nav className="navbar">
            <div className="navbar-container">
                <Link to="/dashboard" className="navbar-logo">
                    📋 Task Manager
                </Link>
                <ul className="navbar-menu">
                    <li><Link to="/dashboard">Dashboard</Link></li>
                    <li><Link to="/tasks">Tasks</Link></li>
                    {user.Roles?.includes('Admin') && (
                        <li><Link to="/admin/analytics">Analytics</Link></li>
                    )}
                    {user.Roles?.includes('Admin') && (
                        <li><Link to="/admin/users">Users</Link></li>
                    )}
                    <li><Link to="/profile">Profile</Link></li>
                    <li className="navbar-notification-li">
                        <ThemeToggle />
                    </li>
                    <li className="navbar-notification-li">
                        <NotificationIcon />
                    </li>
                    <li>
                        <span className="user-name">
                            {user.FirstName} {user.LastName}
                            {user.Roles?.includes('Admin') && <span className="admin-badge">Admin</span>}
                        </span>
                    </li>
                    <li>
                        <button onClick={handleLogout} className="btn btn-danger btn-sm">
                            Logout
                        </button>
                    </li>
                </ul>
            </div>
        </nav>
    );
};

export default Navbar;