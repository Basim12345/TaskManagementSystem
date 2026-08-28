import React, { useEffect, useState } from 'react';
import Navbar from '../Layout/Navbar';
import { userService } from '../../services/api';
import './AdminUsers.css';

const AdminUsers = () => {
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');
    const [success, setSuccess] = useState('');
    const [deletingId, setDeletingId] = useState('');
    const currentUser = JSON.parse(localStorage.getItem('user') || '{}');

    useEffect(() => {
        fetchUsers();
    }, []);

    const fetchUsers = async () => {
        setLoading(true);
        setError('');
        try {
            const response = await userService.getAllUsers();
            setUsers(response.data || []);
        } catch (err) {
            setError(err.response?.data?.message || 'Failed to load users.');
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async (user) => {
        const confirmed = window.confirm(
            `Delete ${user.fullName || user.email}? Their assigned tasks will also be removed. This cannot be undone.`
        );
        if (!confirmed) return;

        setDeletingId(user.id);
        setError('');
        setSuccess('');
        try {
            await userService.deleteUser(user.id);
            setUsers((prev) => prev.filter((u) => u.id !== user.id));
            setSuccess(`${user.fullName || user.email} was deleted.`);
        } catch (err) {
            setError(err.response?.data?.message || 'Failed to delete user.');
        } finally {
            setDeletingId('');
        }
    };

    const canDelete = (user) => {
        const roles = user.roles || [];
        if (roles.some((role) => role.toLowerCase() === 'admin')) return false;
        if (user.id === (currentUser.UserId || currentUser.userId)) return false;
        return true;
    };

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="admin-users-page">
                    <header className="admin-users-header">
                        <h1>Manage Users</h1>
                        <p>Only admins can delete registered user profiles. Users cannot delete their own accounts.</p>
                    </header>

                    {error && <div className="error">{error}</div>}
                    {success && <div className="success">{success}</div>}

                    {loading ? (
                        <div className="loading">Loading users...</div>
                    ) : (
                        <div className="admin-users-table-wrap">
                            <table className="admin-users-table">
                                <thead>
                                    <tr>
                                        <th>Name</th>
                                        <th>Email</th>
                                        <th>Role</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {users.map((user) => (
                                        <tr key={user.id}>
                                            <td><strong>{user.fullName}</strong></td>
                                            <td>{user.email}</td>
                                            <td>
                                                {(user.roles || []).map((role) => (
                                                    <span key={role} className={`role-badge ${role.toLowerCase()}`}>
                                                        {role}
                                                    </span>
                                                ))}
                                            </td>
                                            <td>
                                                {canDelete(user) ? (
                                                    <button
                                                        className="btn btn-danger btn-sm"
                                                        onClick={() => handleDelete(user)}
                                                        disabled={deletingId === user.id}
                                                    >
                                                        {deletingId === user.id ? 'Deleting...' : 'Delete'}
                                                    </button>
                                                ) : (
                                                    <span className="admin-users-protected">Protected</span>
                                                )}
                                            </td>
                                        </tr>
                                    ))}
                                    {users.length === 0 && (
                                        <tr>
                                            <td colSpan="4">No users found.</td>
                                        </tr>
                                    )}
                                </tbody>
                            </table>
                        </div>
                    )}
                </div>
            </div>
        </>
    );
};

export default AdminUsers;
