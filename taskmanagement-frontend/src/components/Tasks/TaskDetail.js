

import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { taskService } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './Tasks.css';

const TaskDetail = () => {
    const { id } = useParams();
    const [task, setTask] = useState(null);
    const [loading, setLoading] = useState(true);
    const navigate = useNavigate();

    const fetchTask = useCallback(async () => {
        try {
            const response = await taskService.getTask(id);
            setTask(response.data);
        } catch (error) {
            console.error('Error fetching task:', error);
            alert('Task not found');
            navigate('/tasks');
        } finally {
            setLoading(false);
        }
    }, [id, navigate]);

    useEffect(() => {
        fetchTask();
    }, [fetchTask]);

    const handleDelete = async () => {
        if (window.confirm('Are you sure you want to delete this task?')) {
            try {
                await taskService.deleteTask(id);
                navigate('/tasks');
            } catch (error) {
                console.error('Error deleting task:', error);
                alert('Failed to delete task');
            }
        }
    };

    const getStatusColor = (status) => {
        const colors = {
            Pending: '#ffc107',
            InProgress: '#17a2b8',
            Completed: '#28a745'
        };
        return colors[status] || '#6c757d';
    };

    const getPriorityColor = (priority) => {
        const colors = {
            Low: '#6c757d',
            Medium: '#ffc107',
            High: '#dc3545'
        };
        return colors[priority] || '#6c757d';
    };

    if (loading) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="loading">Loading task...</div>
                </div>
            </>
        );
    }

    if (!task) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="error">Task not found</div>
                </div>
            </>
        );
    }

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="task-detail">
                    <div className="detail-header">
                        <h1>{task.Title}</h1>
                        <div className="detail-actions">
                            <button
                                className="btn btn-secondary"
                                onClick={() => navigate(`/tasks/edit/${id}`)}
                            >
                                ✏️ Edit
                            </button>
                            <button
                                className="btn btn-danger"
                                onClick={handleDelete}
                            >
                                🗑️ Delete
                            </button>
                            <button
                                className="btn btn-primary"
                                onClick={() => navigate('/tasks')}
                            >
                                ← Back
                            </button>
                        </div>
                    </div>

                    <div className="detail-content">
                        <div className="detail-section">
                            <h3>Description</h3>
                            <p>{task.Description || 'No description provided'}</p>
                        </div>

                        <div className="detail-grid">
                            <div className="detail-item">
                                <label>Status</label>
                                <span
                                    className="badge"
                                    style={{ backgroundColor: getStatusColor(task.Status), color: 'white' }}
                                >
                                    {task.Status}
                                </span>
                            </div>

                            <div className="detail-item">
                                <label>Priority</label>
                                <span
                                    className="badge"
                                    style={{ backgroundColor: getPriorityColor(task.Priority), color: 'white' }}
                                >
                                    {task.Priority}
                                </span>
                            </div>

                            <div className="detail-item">
                                <label>Category</label>
                                <span>{task.Category || 'Uncategorized'}</span>
                            </div>

                            <div className="detail-item">
                                <label>Assigned To</label>
                                <span>👤 {task.AssignedToUserName}</span>
                            </div>

                            <div className="detail-item">
                                <label>Due Date</label>
                                <span>
                                    {task.DueDate
                                        ? `📅 ${new Date(task.DueDate).toLocaleDateString()}`
                                        : 'No due date'}
                                </span>
                            </div>

                            <div className="detail-item">
                                <label>Created At</label>
                                <span>{new Date(task.CreatedAt).toLocaleString()}</span>
                            </div>

                            {task.UpdatedAt && (
                                <div className="detail-item">
                                    <label>Last Updated</label>
                                    <span>{new Date(task.UpdatedAt).toLocaleString()}</span>
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            </div>
        </>
    );
};

export default TaskDetail;
