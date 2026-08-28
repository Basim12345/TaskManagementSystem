

import React, { useState, useEffect, useCallback } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { taskService, userService } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './Tasks.css';

const NewTask = () => {
    const { id } = useParams();
    const isEdit = Boolean(id);
    const navigate = useNavigate();
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    const isAdmin = user.Roles?.includes('Admin');

    const [formData, setFormData] = useState({
        Title: '',
        Description: '',
        Status: 'Pending',
        Priority: 'Medium',
        Category: '',
        DueDate: '',
        AssignedToUserId: ''
    });
    const [users, setUsers] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState('');

    const fetchUsers = useCallback(async () => {
        try {
            const response = await userService.getAllUsers();
            setUsers(response.data);
        } catch (error) {
            console.error('Error fetching users:', error);
        }
    }, []);

    const fetchTask = useCallback(async () => {
        try {
            const response = await taskService.getTask(id);
            const task = response.data;
            setFormData({
                Title: task.Title,
                Description: task.Description,
                Status: task.Status,
                Priority: task.Priority,
                Category: task.Category,
                DueDate: task.DueDate ? task.DueDate.split('T')[0] : '',
                AssignedToUserId: task.AssignedToUserId
            });
        } catch (error) {
            console.error('Error fetching task:', error);
            alert('Task not found');
            navigate('/tasks');
        }
    }, [id, navigate]);

    useEffect(() => {
        if (isAdmin) {
            fetchUsers();
        }
        if (isEdit) {
            fetchTask();
        }
    }, [fetchTask, fetchUsers, isAdmin, isEdit]);

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        try {
            if (isEdit) {
                await taskService.updateTask(id, formData);
            } else {
                await taskService.createTask(formData);
            }
            navigate('/tasks');
        } catch (err) {
            console.error('Error saving task:', err);
            setError('Failed to save task. Please try again.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="task-form-container">
                    <h1>{isEdit ? '✏️ Edit Task' : '➕ Create New Task'}</h1>
                    <form onSubmit={handleSubmit} className="task-form">
                        <div className="form-group">
                            <label>Title *</label>
                            <input
                                type="text"
                                name="Title"
                                value={formData.Title}
                                onChange={handleChange}
                                required
                                placeholder="Enter task title"
                            />
                        </div>

                        <div className="form-group">
                            <label>Description</label>
                            <textarea
                                name="Description"
                                value={formData.Description}
                                onChange={handleChange}
                                placeholder="Enter task description"
                                rows="4"
                            />
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label>Status *</label>
                                <select name="Status" value={formData.Status} onChange={handleChange} required>
                                    <option value="Pending">Pending</option>
                                    <option value="InProgress">In Progress</option>
                                    <option value="Completed">Completed</option>
                                </select>
                            </div>

                            <div className="form-group">
                                <label>Priority *</label>
                                <select name="Priority" value={formData.Priority} onChange={handleChange} required>
                                    <option value="Low">Low</option>
                                    <option value="Medium">Medium</option>
                                    <option value="High">High</option>
                                </select>
                            </div>
                        </div>

                        <div className="form-row">
                            <div className="form-group">
                                <label>Category</label>
                                <input
                                    type="text"
                                    name="Category"
                                    value={formData.Category}
                                    onChange={handleChange}
                                    placeholder="e.g., Work, Personal, Shopping"
                                />
                            </div>

                            <div className="form-group">
                                <label>Due Date</label>
                                <input
                                    type="date"
                                    name="DueDate"
                                    value={formData.DueDate}
                                    onChange={handleChange}
                                    min={new Date().toISOString().split('T')[0]}
                                />
                            </div>
                        </div>

                        {isAdmin && users.length > 0 && (
                            <div className="form-group">
                                <label>Assign To</label>
                                <select
                                    name="AssignedToUserId"
                                    value={formData.AssignedToUserId}
                                    onChange={handleChange}
                                >
                                    <option value="">Select User (Optional)</option>
                                    {users.map(u => (
                                        <option key={u.id} value={u.id}>
                                            {u.fullName} ({u.email})
                                        </option>
                                    ))}
                                </select>
                            </div>
                        )}

                        {error && <div className="error">{error}</div>}

                        <div className="form-actions">
                            <button type="submit" className="btn btn-primary" disabled={loading}>
                                {loading ? 'Saving...' : isEdit ? '💾 Update Task' : '➕ Create Task'}
                            </button>
                            <button
                                type="button"
                                className="btn btn-secondary"
                                onClick={() => navigate('/tasks')}
                            >
                                ❌ Cancel
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </>
    );
};

export default NewTask;
