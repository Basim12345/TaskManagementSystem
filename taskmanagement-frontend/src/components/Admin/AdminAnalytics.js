import React, { useState, useEffect, useMemo, useCallback } from 'react';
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
    ScatterChart,
    Scatter,
    ZAxis
} from 'recharts';
import Navbar from '../Layout/Navbar';
import { analyticsService } from '../../services/api';
import './AdminAnalytics.css';

const STATUS_COLORS = { Pending: '#f59e0b', InProgress: '#06b6d4', Completed: '#10b981' };
const PRIORITY_COLORS = { Low: '#94a3b8', Medium: '#f59e0b', High: '#ef4444' };
const CHART_COLORS = ['#6366f1', '#8b5cf6', '#ec4899', '#06b6d4', '#10b981', '#f59e0b', '#f97316', '#14b8a6'];
const GRID_STROKE = 'var(--border)';

const ChartEmpty = ({ message }) => (
    <p className="analytics-chart-empty">{message}</p>
);

const heatColor = (value, max) => {
    if (!value || max <= 0) return 'var(--bg-muted)';
    const t = Math.min(1, value / max);
    const r = Math.round(99 + (15 - 99) * t);
    const g = Math.round(102 + (23 - 102) * t);
    const b = Math.round(241 + (42 - 241) * t);
    return `rgb(${r}, ${g}, ${b})`;
};

const AnalyticsHeatmap = ({ heatmap }) => {
    const rows = heatmap?.Rows || [];
    const columns = heatmap?.Columns || [];
    const cells = heatmap?.Cells || [];
    const max = cells.reduce((m, c) => Math.max(m, c.Value || 0), 0);

    if (!rows.length || !columns.length) {
        return <ChartEmpty message="No heatmap data yet. Create tasks with categories to populate this view." />;
    }

    const lookup = {};
    cells.forEach((c) => {
        lookup[`${c.Row}|${c.Column}`] = c.Value || 0;
    });

    return (
        <div className="heatmap-wrap">
            <div
                className="heatmap-grid"
                style={{ gridTemplateColumns: `minmax(110px, 1fr) repeat(${columns.length}, minmax(90px, 1fr))` }}
            >
                <div className="heatmap-corner" />
                {columns.map((col) => (
                    <div key={col} className="heatmap-col-header">{col === 'InProgress' ? 'In Progress' : col}</div>
                ))}
                {rows.map((row) => (
                    <React.Fragment key={row}>
                        <div className="heatmap-row-header">{row}</div>
                        {columns.map((col) => {
                            const value = lookup[`${row}|${col}`] ?? 0;
                            const intense = max > 0 && value / max > 0.55;
                            return (
                                <div
                                    key={`${row}-${col}`}
                                    className={`heatmap-cell ${intense ? 'heatmap-cell-intense' : ''}`}
                                    style={{ background: heatColor(value, max) }}
                                    title={`${row} / ${col}: ${value} task${value === 1 ? '' : 's'}`}
                                >
                                    {value}
                                </div>
                            );
                        })}
                    </React.Fragment>
                ))}
            </div>
        </div>
    );
};

const AdminAnalytics = () => {
    const [overview, setOverview] = useState(null);
    const [userPerformance, setUserPerformance] = useState([]);
    const [taskTrend, setTaskTrend] = useState([]);
    const [charts, setCharts] = useState(null);
    const trendFrom = '2026-08-23';
    const trendTo = '2026-09-23';
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    const fetchAll = useCallback(async () => {
        setLoading(true);
        setError('');
        try {
            const [overviewRes, perfRes, trendRes, chartsRes] = await Promise.all([
                analyticsService.getOverview(),
                analyticsService.getUserPerformance(),
                analyticsService.getTaskTrend(trendFrom, trendTo),
                analyticsService.getCharts()
            ]);
            setOverview(overviewRes.data);
            setUserPerformance(perfRes.data || []);
            setTaskTrend(trendRes.data || []);
            setCharts(chartsRes.data || null);
        } catch (err) {
            setError(err.response?.data?.message || 'Failed to load analytics.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        fetchAll();
    }, [fetchAll]);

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

    const categoryBarData = charts?.CategoryCounts || [];
    const histogramData = charts?.AgeHistogram || [];
    const scatterData = useMemo(() => charts?.ScatterPoints || [], [charts]);
    const donutData = categoryBarData.filter(d => d.Count > 0);

    const scatterByPriority = useMemo(() => ({
        Low: scatterData.filter(p => p.Priority === 'Low'),
        Medium: scatterData.filter(p => p.Priority === 'Medium'),
        High: scatterData.filter(p => p.Priority === 'High')
    }), [scatterData]);

    const userScatter = useMemo(
        () => userPerformance.map(u => ({
            x: u.TotalTasks,
            y: u.CompletionRatePercent,
            name: u.FullName
        })),
        [userPerformance]
    );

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

    return (
        <>
            <Navbar />
            <div className="container">
                <div className="analytics-page">
                    <header className="analytics-header">
                        <h1>📊 Statistical Analytics</h1>
                        <p className="analytics-subtitle">Track performance, task completion, and trends (Admin only)</p>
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

                        <div className="analytics-chart-card">
                            <h3>Donut — Tasks by Category</h3>
                            <p className="analytics-chart-caption">Share of work across categories</p>
                            {donutData.length > 0 ? (
                                <ResponsiveContainer width="100%" height={280}>
                                    <PieChart>
                                        <Pie
                                            data={donutData}
                                            dataKey="Count"
                                            nameKey="Name"
                                            cx="50%"
                                            cy="50%"
                                            innerRadius={58}
                                            outerRadius={90}
                                            paddingAngle={2}
                                            label={({ Name, Count }) => `${Name}: ${Count}`}
                                        >
                                            {donutData.map((entry, index) => (
                                                <Cell key={entry.Name} fill={CHART_COLORS[index % CHART_COLORS.length]} />
                                            ))}
                                        </Pie>
                                        <Tooltip />
                                        <Legend />
                                    </PieChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No category data available." />
                            )}
                        </div>

                        <div className="analytics-chart-card">
                            <h3>Bar Chart — Tasks by Category</h3>
                            <p className="analytics-chart-caption">Volume of tasks in each category</p>
                            {categoryBarData.length > 0 ? (
                                <ResponsiveContainer width="100%" height={280}>
                                    <BarChart data={categoryBarData} margin={{ top: 10, right: 16, left: 0, bottom: 8 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis dataKey="Name" tick={{ fontSize: 12 }} />
                                        <YAxis allowDecimals={false} tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Bar dataKey="Count" name="Tasks" fill="#6366f1" radius={[6, 6, 0, 0]} />
                                    </BarChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No category data available." />
                            )}
                        </div>

                        <div className="analytics-chart-card analytics-chart-wide">
                            <h3>Line Graph — Created vs Completed</h3>
                            <p className="analytics-chart-caption">Daily trend for the selected period</p>
                            {taskTrend.length > 0 ? (
                                <ResponsiveContainer width="100%" height={300}>
                                    <LineChart data={taskTrend} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis dataKey="Date" tick={{ fontSize: 11 }} />
                                        <YAxis allowDecimals={false} tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Legend />
                                        <Line type="monotone" dataKey="CreatedCount" name="Created" stroke="#6366f1" strokeWidth={2} dot={{ r: 3 }} />
                                        <Line type="monotone" dataKey="CompletedCount" name="Completed" stroke="#10b981" strokeWidth={2} dot={{ r: 3 }} />
                                    </LineChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No trend data for this period." />
                            )}
                        </div>

                        <div className="analytics-chart-card analytics-chart-wide">
                            <h3>Histogram — Task Age Distribution</h3>
                            <p className="analytics-chart-caption">How long tasks stay open (completed tasks use time to completion)</p>
                            {histogramData.some(b => b.Count > 0) ? (
                                <ResponsiveContainer width="100%" height={300}>
                                    <BarChart data={histogramData} margin={{ top: 10, right: 20, left: 0, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis dataKey="Bucket" tick={{ fontSize: 12 }} />
                                        <YAxis allowDecimals={false} tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Bar dataKey="Count" name="Tasks" fill="#8b5cf6" radius={[6, 6, 0, 0]} />
                                    </BarChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No task age data available." />
                            )}
                        </div>

                        <div className="analytics-chart-card analytics-chart-wide">
                            <h3>Scatter Plot — Age vs Priority</h3>
                            <p className="analytics-chart-caption">Each point is a task. Y-axis: 1 = Low, 2 = Medium, 3 = High</p>
                            {scatterData.length > 0 ? (
                                <ResponsiveContainer width="100%" height={320}>
                                    <ScatterChart margin={{ top: 10, right: 20, left: 10, bottom: 10 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis type="number" dataKey="AgeDays" name="Age (days)" tick={{ fontSize: 12 }} />
                                        <YAxis
                                            type="number"
                                            dataKey="PriorityValue"
                                            name="Priority"
                                            domain={[0.5, 3.5]}
                                            ticks={[1, 2, 3]}
                                            tickFormatter={(v) => (v === 1 ? 'Low' : v === 2 ? 'Medium' : v === 3 ? 'High' : v)}
                                            tick={{ fontSize: 12 }}
                                        />
                                        <ZAxis range={[80, 80]} />
                                        <Tooltip
                                            cursor={{ strokeDasharray: '3 3' }}
                                            formatter={(value, name) => [value, name]}
                                            labelFormatter={() => ''}
                                            content={({ payload }) => {
                                                if (!payload?.length) return null;
                                                const p = payload[0].payload;
                                                return (
                                                    <div className="analytics-tooltip">
                                                        <strong>{p.Title}</strong>
                                                        <div>Age: {p.AgeDays} days</div>
                                                        <div>Priority: {p.Priority}</div>
                                                        <div>Status: {p.Status}</div>
                                                    </div>
                                                );
                                            }}
                                        />
                                        <Legend />
                                        <Scatter name="Low" data={scatterByPriority.Low} fill={PRIORITY_COLORS.Low} />
                                        <Scatter name="Medium" data={scatterByPriority.Medium} fill={PRIORITY_COLORS.Medium} />
                                        <Scatter name="High" data={scatterByPriority.High} fill={PRIORITY_COLORS.High} />
                                    </ScatterChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No scatter data available." />
                            )}
                        </div>

                        <div className="analytics-chart-card analytics-chart-wide">
                            <h3>Scatter Plot — Workload vs Completion Rate</h3>
                            <p className="analytics-chart-caption">Each point is a user (total assigned tasks vs % completed)</p>
                            {userScatter.length > 0 ? (
                                <ResponsiveContainer width="100%" height={300}>
                                    <ScatterChart margin={{ top: 10, right: 20, left: 10, bottom: 10 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis type="number" dataKey="x" name="Total tasks" tick={{ fontSize: 12 }} />
                                        <YAxis type="number" dataKey="y" name="Completion %" domain={[0, 100]} unit="%" tick={{ fontSize: 12 }} />
                                        <ZAxis range={[90, 90]} />
                                        <Tooltip
                                            cursor={{ strokeDasharray: '3 3' }}
                                            content={({ payload }) => {
                                                if (!payload?.length) return null;
                                                const p = payload[0].payload;
                                                return (
                                                    <div className="analytics-tooltip">
                                                        <strong>{p.name}</strong>
                                                        <div>Total tasks: {p.x}</div>
                                                        <div>Completion: {p.y}%</div>
                                                    </div>
                                                );
                                            }}
                                        />
                                        <Scatter name="Users" data={userScatter} fill="#ec4899" />
                                    </ScatterChart>
                                </ResponsiveContainer>
                            ) : (
                                <ChartEmpty message="No user performance data available." />
                            )}
                        </div>

                        <div className="analytics-chart-card analytics-chart-wide">
                            <h3>Heatmap — Category vs Status</h3>
                            <p className="analytics-chart-caption">Darker cells mean more tasks in that category and status</p>
                            <AnalyticsHeatmap heatmap={charts?.Heatmap} />
                        </div>

                        {userPerformance.length > 0 && (
                            <div className="analytics-chart-card analytics-chart-wide">
                                <h3>User Performance (Task Completion)</h3>
                                <ResponsiveContainer width="100%" height={320}>
                                    <BarChart data={userPerformance} layout="vertical" margin={{ top: 10, right: 30, left: 100, bottom: 0 }}>
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
                                        <XAxis type="number" tick={{ fontSize: 12 }} />
                                        <YAxis type="category" dataKey="FullName" width={90} tick={{ fontSize: 12 }} />
                                        <Tooltip />
                                        <Legend />
                                        <Bar dataKey="PendingCount" name="Pending" stackId="a" fill="#f59e0b" />
                                        <Bar dataKey="InProgressCount" name="In Progress" stackId="a" fill="#06b6d4" />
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
                                        <CartesianGrid strokeDasharray="3 3" stroke={GRID_STROKE} />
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
