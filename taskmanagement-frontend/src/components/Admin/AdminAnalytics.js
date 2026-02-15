import React, { useState, useEffect } from 'react';
import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    Legend,
    ResponsiveContainer,
    PieChart,
    Pie,
    Cell,
    LineChart,
    Line,
    AreaChart,
    Area
} from 'recharts';
import Navbar from '../Layout/Navbar';
import { analyticsService } from '../../services/api';
import './AdminAnalytics.css';

const STATUS_COLORS = { Pending: '#f59e0b', InProgress: '#06b6d4', Completed: '#10b981' };
const PRIORITY_COLORS = { Low: '#94a3b8', Medium: '#f59e0b', High: '#ef4444' };
const CHART_COLORS = ['#6366f1', '#8b5cf6', '#ec4899', '#06b6d4', '#10b981', '#f59e0b'];

const AdminAnalytics = () => {
    const [overview, setOverview] = useState(null);
    const [userPerformance, setUserPerformance] = useState([]);
    const [taskTrend, setTaskTrend] = useState([]);
    const [trendDays, setTrendDays] = useState(30);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        fetchAll();
    }, [trendDays]);

    const fetchAll = async () => {
        setLoading(true);
        setError('');
        try {
            const [overviewRes, perfRes, trendRes] = await Promise.all([
                analyticsService.getOverview(),
                analyticsService.getUserPerformance(),
                analyticsService.getTaskTrend(trendDays)
            ]);
            setOverview(overviewRes.data);
            setUserPerformance(perfRes.data || []);
            setTaskTrend(trendRes.data || []);
        } catch (err) {
            setError(err.response?.data?.message || 'Failed to load analytics.');
        } finally {
            setLoading(false);
        }
    };

    if (loading && !overview) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="loading">Loading analytics...</div>
                </div>
            </>
        );
    }

    if (error) {
        return (
            <>
                <Navbar />
                <div className="container">
                    <div className="analytics-error">{error}</div>
                </div>
            </>
        );
    }

    const statusData = overview
        ? [
            { name: 'Pending', value: overview.PendingCount, color: STATUS_COLORS.Pending },
            { name: 'In Progress', value: overview.InProgressCount, color: STATUS_COLORS.InProgress },
            { name: 'Completed', value: overview.CompletedCount, color: STATUS_COLORS.Completed }
        ].filter(d => d.value > 0)
        : [];

    const priorityData = overview
        ? [
            { name: 'Low', value: overview.LowPriorityCount, color: PRIORITY_COLORS.Low },
            { name: 'Medium', value: overview.MediumPriorityCount, color: PRIORITY_COLORS.Medium },
            { name: 'High', value: overview.HighPriorityCount, color: PRIORITY_COLORS.High }
        ].filter(d => d.value > 0)
        : [];

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="analytics-page">
                    <header className="analytics-header">
                        <h1>📊 Statistical Analytics</h1>
                        <p className="analytics-subtitle">Track performance, task completion, and trends (Admin only)</p>
                        <div className="analytics-trend-control">
                            <label>Task trend period:</label>
                            <select value={trendDays} onChange={(e) => setTrendDays(Number(e.target.value))}>
                                <option value={7}>Last 7 days</option>
                                <option value={14}>Last 14 days</option>
                                <option value={30}>Last 30 days</option>
                                <option value={90}>Last 90 days</option>
                            </select>
                        </div>
                    </header>

                    {overview && (
                        <section className="analytics-overview-cards">
                            <div className="analytics-card overview-total">
                                <span className="analytics-card-label">Total Tasks</span>
                                <span className="analytics-card-value">{overview.TotalTasks}</span>
                            </div>
                            <div className="analytics-card overview-users">
                                <span className="analytics-card-label">Total Users</span>
                                <span className="analytics-card-value">{overview.TotalUsers}</span>
                            </div>
                            <div className="analytics-card overview-completed">
                                <span className="analytics-card-label">Completed</span>
                                <span className="analytics-card-value">{overview.CompletedCount}</span>
                            </div>
                        </section>
                    )}

                    <div className="analytics-charts-grid">
                        {statusData.length > 0 && (
                            <div className="analytics-chart-card">
                                <h3>Tasks by Status</h3>
                                <ResponsiveContainer width="100%" height={280}>
                                    <PieChart>
                                        <Pie
                                            data={statusData}
                                            dataKey="value"
                                            nameKey="name"
                                            cx="50%"
                                            cy="50%"
                                            outerRadius={90}
                                            label={({ name, value }) => `${name}: ${value}`}
                                        >
                                            {statusData.map((entry, index) => (
                                                <Cell key={index} fill={entry.color} />
                                            ))}
                                        </Pie>
                                        <Tooltip />
                                    </PieChart>
                                </ResponsiveContainer>
                            </div>
                        )}

                        {priorityData.length > 0 && (
                            <div className="analytics-chart-card">
                                <h3>Tasks by Priority</h3>
                                <ResponsiveContainer width="100%" height={280}>
                                    <PieChart>
                                        <Pie
                                            data={priorityData}
                                            dataKey="value"
                                            nameKey="name"
                                            cx="50%"
                                            cy="50%"
                                            outerRadius={90}
                                            label={({ name, value }) => `${name}: ${value}`}
                                        >
                                            {priorityData.map((entry, index) => (
                                                <Cell key={index} fill={entry.color} />
                                            ))}
                                        </Pie>
                                        <Tooltip />
                                    </PieChart>
                                </ResponsiveContainer>
                            </div>
                        )}

                        {taskTrend.length > 0 && (
                            <div className="analytics-chart-card analytics-chart-wide">
                                <h3>Task Trend (Created vs Completed)</h3>
                                <ResponsiveContainer width="100%" height={300}>
                                    <AreaChart data={taskTrend} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
                                        <defs>
                                            <linearGradient id="colorCreated" x1="0" y1="0" x2="0" y2="1">
                                                <stop offset="5%" stopColor="#6366f1" stopOpacity={0.4} />
                                                <stop offset="95%" stopColor="#6366f1" stopOpacity={0} />
                                            </linearGradient>
                                            <linearGradient id="colorCompleted" x1="0" y1="0" x2="0" y2="1">
                                                <stop offset="5%" stopColor="#10b981" stopOpacity={0.4} />
                                                <stop offset="95%" stopColor="#10b981" stopOpacity={0} />
                                            </linearGradient>
                                        </defs>
                                        <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                                        <XAxis dataKey="Date" tick={{ fontSize: 12 }} />
                                        <YAxis tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Legend />
                                        <Area type="monotone" dataKey="CreatedCount" name="Created" stroke="#6366f1" fillOpacity={1} fill="url(#colorCreated)" strokeWidth={2} />
                                        <Area type="monotone" dataKey="CompletedCount" name="Completed" stroke="#10b981" fillOpacity={1} fill="url(#colorCompleted)" strokeWidth={2} />
                                    </AreaChart>
                                </ResponsiveContainer>
                            </div>
                        )}

                        {userPerformance.length > 0 && (
                            <div className="analytics-chart-card analytics-chart-wide">
                                <h3>User Performance (Task Completion)</h3>
                                <ResponsiveContainer width="100%" height={320}>
                                    <BarChart data={userPerformance} layout="vertical" margin={{ top: 10, right: 30, left: 100, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                                        <XAxis type="number" tick={{ fontSize: 12 }} />
                                        <YAxis type="category" dataKey="FullName" width={90} tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Legend />
                                        <Bar dataKey="PendingCount" name="Pending" stackId="a" fill="#f59e0b" radius={[0, 0, 0, 0]} />
                                        <Bar dataKey="InProgressCount" name="In Progress" stackId="a" fill="#06b6d4" radius={[0, 0, 0, 0]} />
                                        <Bar dataKey="CompletedCount" name="Completed" stackId="a" fill="#10b981" radius={[0, 4, 4, 0]} />
                                    </BarChart>
                                </ResponsiveContainer>
                            </div>
                        )}

                        {userPerformance.length > 0 && (
                            <div className="analytics-chart-card analytics-chart-wide">
                                <h3>Completion Rate by User (%)</h3>
                                <ResponsiveContainer width="100%" height={300}>
                                    <BarChart data={userPerformance} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
                                        <XAxis dataKey="FullName" tick={{ fontSize: 11 }} angle={-25} textAnchor="end" height={70} />
                                        <YAxis domain={[0, 100]} tick={{ fontSize: 12 }} unit="%" />
                                        <Tooltip formatter={(value) => [`${value}%`, 'Completion rate']} />
                                        <Bar dataKey="CompletionRatePercent" name="Completion %" fill="#8b5cf6" radius={[4, 4, 0, 0]} />
                                    </BarChart>
                                </ResponsiveContainer>
                            </div>
                        )}
                    </div>

                    {userPerformance.length > 0 && (
                        <section className="analytics-table-section">
                            <h3>User Performance Summary</h3>
                            <div className="analytics-table-wrap">
                                <table className="analytics-table">
                                    <thead>
                                        <tr>
                                            <th>User</th>
                                            <th>Email</th>
                                            <th>Total</th>
                                            <th>Pending</th>
                                            <th>In Progress</th>
                                            <th>Completed</th>
                                            <th>Completion %</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {userPerformance.map((u) => (
                                            <tr key={u.UserId}>
                                                <td><strong>{u.FullName}</strong></td>
                                                <td>{u.Email}</td>
                                                <td>{u.TotalTasks}</td>
                                                <td>{u.PendingCount}</td>
                                                <td>{u.InProgressCount}</td>
                                                <td>{u.CompletedCount}</td>
                                                <td><span className="completion-badge">{u.CompletionRatePercent}%</span></td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        </section>
                    )}
                </div>
            </div>
        </>
    );
};

export default AdminAnalytics;
