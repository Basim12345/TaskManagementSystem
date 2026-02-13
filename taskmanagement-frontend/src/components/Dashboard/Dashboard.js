

import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { taskService } from '../../services/api';
import Navbar from '../Layout/Navbar';
import './Dashboard.css';

const Dashboard = () => {
    const [statistics, setStatistics] = useState({
        CompletedCount: 0,
        InProgressCount: 0,
        PendingCount: 0,
        TotalCount: 0
    });
    const [loading, setLoading] = useState(true);
    const navigate = useNavigate();

    useEffect(() => {
        fetchStatistics();
    }, []);

    const fetchStatistics = async () => {
        try {
            const response = await taskService.getStatistics();
            setStatistics(response.data);
        } catch (error) {
            console.error('Error fetching statistics:', error);
        } finally {
            setLoading(false);
        }
    };

    if (loading) {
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
                    <div className="stats-grid">
                        <div className="stat-card pending">
                            <div className="stat-icon">??</div>
                            <div className="stat-info">
                                <h3>{statistics.PendingCount}</h3>
                                <p>Pending Tasks</p>
                            </div>
                        </div>
                        <div className="stat-card inprogress">
                            <div className="stat-icon">?</div>
                            <div className="stat-info">
                                <h3>{statistics.InProgressCount}</h3>
                                <p>In Progress</p>
                            </div>
                        </div>
                        <div className="stat-card completed">
                            <div className="stat-icon">?</div>
                            <div className="stat-info">
                                <h3>{statistics.CompletedCount}</h3>
                                <p>Completed</p>
                            </div>
                        </div>
                        <div className="stat-card total">
                            <div className="stat-icon">??</div>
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