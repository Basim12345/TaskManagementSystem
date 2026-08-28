import React, { useState, useEffect, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { taskService, addSignalRListener, removeSignalRListener } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './Dashboard.css';

const EMPTY_STATS = {
    CompletedCount: 0,
    InProgressCount: 0,
    PendingCount: 0,
    TotalCount: 0
};

const MAX_RETRIES = 3;
const RETRY_DELAY_MS = 1500;

const normalizeStats = (data) => {
    if (!data || typeof data !== 'object') return { ...EMPTY_STATS };
    return {
        CompletedCount: Number(data.CompletedCount ?? data.completedCount ?? 0),
        InProgressCount: Number(data.InProgressCount ?? data.inProgressCount ?? 0),
        PendingCount: Number(data.PendingCount ?? data.pendingCount ?? 0),
        TotalCount: Number(data.TotalCount ?? data.totalCount ?? 0)
    };
};

const Dashboard = () => {
    const [statistics, setStatistics] = useState({ ...EMPTY_STATS });
    const [error, setError] = useState(null);
    const [initialized, setInitialized] = useState(false);
    const navigate = useNavigate();

    const fetchStatistics = useCallback(async (attempt = 1, showLoading = true) => {
        if (attempt === 1 && showLoading) {
            setInitialized(false);
        }
        setError(null);
        try {
            const response = await taskService.getStatistics();
            setStatistics(normalizeStats(response.data));
            setInitialized(true);
        } catch (err) {
            console.error(`Error fetching statistics (attempt ${attempt}):`, err);
            if (attempt < MAX_RETRIES) {
                setTimeout(() => fetchStatistics(attempt + 1, showLoading), RETRY_DELAY_MS);
            } else {
                setError('Could not load dashboard statistics. Please make sure the API is running.');
                setInitialized(true);
            }
        }
    }, []);

    useEffect(() => {
        fetchStatistics(1, true);

        const handlers = {
            onTaskCreated: () => fetchStatistics(1, false),
            onTaskUpdated: () => fetchStatistics(1, false),
            onTaskDeleted: () => fetchStatistics(1, false)
        };
        addSignalRListener(handlers);

        const onFocus = () => fetchStatistics(1, false);
        window.addEventListener('focus', onFocus);

        return () => {
            removeSignalRListener(handlers);
            window.removeEventListener('focus', onFocus);
        };
    }, [fetchStatistics]);

    if (!initialized && !error) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="loading">Loading dashboard...</div>
                </div>
            </>
        );
    }

    return (
        <>
            {<Navbar />}
            <div className="container">
                <div className="dashboard">
                    <h1>Dashboard</h1>

                    {error && (
                        <div className="dashboard-error">
                            <p>⚠️ {error}</p>
                            <button className="btn btn-primary" onClick={() => fetchStatistics()}>
                                Retry
                            </button>
                        </div>
                    )}

                    <div className="stats-grid">
                        <div className="stat-card pending">
                            <div className="stat-icon">⏳</div>
                            <div className="stat-info">
                                <h3>{statistics.PendingCount}</h3>
                                <p>Pending Tasks</p>
                            </div>
                        </div>
                        <div className="stat-card inprogress">
                            <div className="stat-icon">🔄</div>
                            <div className="stat-info">
                                <h3>{statistics.InProgressCount}</h3>
                                <p>In Progress</p>
                            </div>
                        </div>
                        <div className="stat-card completed">
                            <div className="stat-icon">✅</div>
                            <div className="stat-info">
                                <h3>{statistics.CompletedCount}</h3>
                                <p>Completed</p>
                            </div>
                        </div>
                        <div className="stat-card total">
                            <div className="stat-icon">📋</div>
                            <div className="stat-info">
                                <h3>{statistics.TotalCount}</h3>
                                <p>Total Tasks</p>
                            </div>
                        </div>
                    </div>
                    <div className="dashboard-actions">
                        <button className="btn btn-primary" onClick={() => navigate('/tasks/new')}>
                            + Create New Task
                        </button>
                        <button className="btn btn-secondary" onClick={() => navigate('/tasks')}>
                            View All Tasks
                        </button>
                    </div>
                </div>
            </div>
        </>
    );
};

export default Dashboard;
