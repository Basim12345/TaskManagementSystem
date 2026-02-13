
import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { taskService, initializeSignalR, stopSignalR, getSignalRConnectionState } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './Tasks.css';

const TaskList = () => {
    const [tasks, setTasks] = useState([]);
    const [filteredTasks, setFilteredTasks] = useState([]);
    const [statusFilter, setStatusFilter] = useState('All');
    const [priorityFilter, setPriorityFilter] = useState('All');
    const [searchTerm, setSearchTerm] = useState('');
    const [loading, setLoading] = useState(true);
    const [connectionStatus, setConnectionStatus] = useState('Disconnected');
    const navigate = useNavigate();

    useEffect(() => {
        fetchTasks();

        // Initialize SignalR with real-time updates
        const connection = initializeSignalR(
            (task) => {
                console.log('✓ Real-time: Task created', task);
                setTasks(prev => [task, ...prev]);
                showNotification('New task created!', 'success');
            },
            (task) => {
                console.log('✓ Real-time: Task updated', task);
                setTasks(prev => prev.map(t => t.Id === task.Id ? task : t));
                showNotification('Task updated!', 'info');
            },
            (taskId) => {
                console.log('✓ Real-time: Task deleted', taskId);
                setTasks(prev => prev.filter(t => t.Id !== taskId));
                showNotification('Task deleted!', 'warning');
            }
        );

        // Monitor connection status
        const statusInterval = setInterval(() => {
            setConnectionStatus(getSignalRConnectionState());
        }, 1000);

        return () => {
            stopSignalR();
            clearInterval(statusInterval);
        };
    }, []);

    useEffect(() => {
        applyFilters();
    }, [tasks, statusFilter, priorityFilter, searchTerm]);

    const fetchTasks = async () => {
        try {
            const response = await taskService.getTasks();
            setTasks(response.data);
        } catch (error) {
            console.error('Error fetching tasks:', error);
        } finally {
            setLoading(false);
        }
    };

    const applyFilters = () => {
        let filtered = tasks;

        if (statusFilter !== 'All') {
            filtered = filtered.filter(t => t.Status === statusFilter);
        }

        if (priorityFilter !== 'All') {
            filtered = filtered.filter(t => t.Priority === priorityFilter);
        }

        if (searchTerm) {
            const search = searchTerm.toLowerCase();
            filtered = filtered.filter(t =>
                t.Title.toLowerCase().includes(search) ||
                t.Description.toLowerCase().includes(search) ||
                t.Category.toLowerCase().includes(search)
            );
        }

        setFilteredTasks(filtered);
    };

    const showNotification = (message, type) => {
        // Simple notification - you can enhance this
        const notification = document.createElement('div');
        notification.className = `notification ${type}`;
        notification.textContent = message;
        notification.style.cssText = `
      position: fixed;
      top: 80px;
      right: 20px;
      background: ${type === 'success' ? '#28a745' : type === 'warning' ? '#ffc107' : '#17a2b8'};
      color: white;
      padding: 15px 20px;
      border-radius: 5px;
      box-shadow: 0 2px 8px rgba(0,0,0,0.2);
      z-index: 1000;
      animation: slideIn 0.3s;
    `;
        document.body.appendChild(notification);

        setTimeout(() => {
            notification.style.animation = 'slideOut 0.3s';
            setTimeout(() => notification.remove(), 300);
        }, 3000);
    };

    const handleExportJson = async () => {
        try {
            const response = await taskService.exportJson();
            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `tasks-export-${Date.now()}.json`);
            document.body.appendChild(link);
            link.click();
            link.remove();
            showNotification('Tasks exported to JSON!', 'success');
        } catch (error) {
            console.error('Export failed:', error);
            alert('Export failed. Please try again.');
        }
    };

    const handleExportCsv = async () => {
        try {
            const response = await taskService.exportCsv();
            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', `tasks-export-${Date.now()}.csv`);
            document.body.appendChild(link);
            link.click();
            link.remove();
            showNotification('Tasks exported to CSV!', 'success');
        } catch (error) {
            console.error('Export failed:', error);
            alert('Export failed. Please try again.');
        }
    };

    const handleImport = async (event) => {
        const file = event.target.files[0];
        if (!file) return;

        const reader = new FileReader();
        reader.onload = async (e) => {
            try {
                const importedTasks = JSON.parse(e.target.result);

                // Convert to CreateTaskDto format
                const tasksToImport = importedTasks.map(t => ({
                    Title: t.Title || t.title,
                    Description: t.Description || t.description || '',
                    Status: t.Status || t.status || 'Pending',
                    Priority: t.Priority || t.priority || 'Medium',
                    Category: t.Category || t.category || '',
                    DueDate: t.DueDate || t.dueDate || null
                }));

                const response = await taskService.importTasks(tasksToImport);
                showNotification(`Import successful! ${response.data.imported} tasks imported.`, 'success');
                fetchTasks(); // Refresh list
            } catch (error) {
                console.error('Import failed:', error);
                alert('Import failed. Please check the file format.');
            }
        };
        reader.readAsText(file);

        // Reset file input
        event.target.value = '';
    };

    const getBadgeClass = (value, type) => {
        if (type === 'status') {
            const classes = {
                Pending: 'badge-pending',
                InProgress: 'badge-inprogress',
                Completed: 'badge-completed'
            };
            return classes[value] || 'badge-pending';
        } else {
            const classes = {
                Low: 'badge-low',
                Medium: 'badge-medium',
                High: 'badge-high'
            };
            return classes[value] || 'badge-medium';
        }
    };

    if (loading) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="loading">Loading tasks...</div>
                </div>
            </>
        );
    }

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="tasks-page">
                    <div className="tasks-header">
                        <h1>My Tasks ({filteredTasks.length})</h1>
                        <div className="header-actions">
                            <button className="btn btn-secondary" onClick={handleExportJson} title="Export to JSON">
                                📥 JSON
                            </button>
                            <button className="btn btn-secondary" onClick={handleExportCsv} title="Export to CSV">
                                📥 CSV
                            </button>
                            <label className="btn btn-secondary" title="Import from JSON">
                                📤 Import
                                <input
                                    type="file"
                                    accept=".json"
                                    onChange={handleImport}
                                    style={{ display: 'none' }}
                                />
                            </label>
                            <button className="btn btn-primary" onClick={() => navigate('/tasks/new')}>
                                + New Task
                            </button>
                        </div>
                    </div>

                    <div className="tasks-filters">
                        <input
                            type="text"
                            placeholder="🔍 Search tasks..."
                            value={searchTerm}
                            onChange={e => setSearchTerm(e.target.value)}
                            className="search-input"
                        />
                        <select value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
                            <option value="All">All Status</option>
                            <option value="Pending">Pending</option>
                            <option value="InProgress">In Progress</option>
                            <option value="Completed">Completed</option>
                        </select>
                        <select value={priorityFilter} onChange={e => setPriorityFilter(e.target.value)}>
                            <option value="All">All Priority</option>
                            <option value="Low">Low</option>
                            <option value="Medium">Medium</option>
                            <option value="High">High</option>
                        </select>
                    </div>

                    {filteredTasks.length === 0 ? (
                        <div className="no-tasks">
                            <p>📭 No tasks found</p>
                            <button className="btn btn-primary" onClick={() => navigate('/tasks/new')}>
                                Create Your First Task
                            </button>
                        </div>
                    ) : (
                        <div className="tasks-grid">
                            {filteredTasks.map(task => (
                                <div
                                    key={task.Id}
                                    className="task-card"
                                    onClick={() => navigate(`/tasks/${task.Id}`)}
                                >
                                    <div className="task-card-header">
                                        <h3>{task.Title}</h3>
                                        <span className={`badge ${getBadgeClass(task.Priority, 'priority')}`}>
                                            {task.Priority}
                                        </span>
                                    </div>
                                    <p className="task-description">
                                        {task.Description || 'No description'}
                                    </p>
                                    <div className="task-meta">
                                        <span className={`badge ${getBadgeClass(task.Status, 'status')}`}>
                                            {task.Status}
                                        </span>
                                        {task.Category && (
                                            <span className="category">📁 {task.Category}</span>
                                        )}
                                        {task.DueDate && (
                                            <span className="due-date">
                                                📅 {new Date(task.DueDate).toLocaleDateString()}
                                            </span>
                                        )}
                                    </div>
                                    <div className="task-footer">
                                        <span className="assigned-to">👤 {task.AssignedToUserName}</span>
                                    </div>
                                </div>
                            ))}
                        </div>
                    )}
                </div>
            </div>

            {/* Real-time Connection Indicator */}
            <div className={`realtime-indicator ${connectionStatus !== 'Connected' ? 'disconnected' : ''}`}>
                {connectionStatus === 'Connected' ? '🟢 Real-time Active' : '🔴 Disconnected'}
            </div>
        </>
    );
};

export default TaskList;