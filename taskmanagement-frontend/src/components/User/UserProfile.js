

import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { userService } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './UserProfile.css';

const UserProfile = () => {
    const [profile, setProfile] = useState(null);
    const [loading, setLoading] = useState(true);
    const navigate = useNavigate();

    useEffect(() => {
        fetchProfile();
    }, []);

    const fetchProfile = async () => {
        try {
            const response = await userService.getProfile();
            setProfile(response.data);
        } catch (error) {
            console.error('Error fetching profile:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleLogout = () => {
        if (window.confirm('Are you sure you want to logout?')) {
            localStorage.removeItem('token');
            localStorage.removeItem('user');
            navigate('/login');
        }
    };

    if (loading) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="loading">Loading profile...</div>
                </div>
            </>
        );
    }

    if (!profile) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="error">Failed to load profile</div>
                </div>
            </>
        );
    }

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="profile-page">
                    <h1>User Profile</h1>
                    <div className="profile-card">
                        <div className="profile-avatar">
                            {profile.firstName?.charAt(0)}{profile.lastName?.charAt(0)}
                        </div>
                        <div className="profile-info">
                            <div className="profile-item">
                                <label>Full Name</label>
                                <span>{profile.firstName} {profile.lastName}</span>
                            </div>
                            <div className="profile-item">
                                <label>Email Address</label>
                                <span>{profile.email}</span>
                            </div>
                            <div className="profile-item">
                                <label>User ID</label>
                                <span className="user-id">{profile.userId}</span>
                            </div>
                            <div className="profile-item">
                                <label>Role</label>
                                <div className="role-badges">
                                    {profile.roles && profile.roles.map((role, index) => (
                                        <span key={index} className={`role-badge ${role.toLowerCase()}`}>
                                            {role === 'Admin' ? '👑' : '👤'} {role}
                                        </span>
                                    ))}
                                </div>
                            </div>
                        </div>
                        <div className="profile-actions">
                            <button className="btn btn-secondary" onClick={() => navigate('/dashboard')}>
                                📊 Dashboard
                            </button>
                            <button className="btn btn-secondary" onClick={() => navigate('/tasks')}>
                                📋 My Tasks
                            </button>
                            <button className="btn btn-danger" onClick={handleLogout}>
                                🚪 Logout
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </>
    );
};

export default UserProfile;