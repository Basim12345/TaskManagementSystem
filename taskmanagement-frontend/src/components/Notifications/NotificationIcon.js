import React, { useState, useRef, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useNotifications } from '../../context/NotificationContext';
import './NotificationIcon.css';

const TYPE_ICONS = {
    task_created: '🆕',
    task_updated: '✏️',
    task_deleted: '🗑️',
    deadline_today: '📅',
    deadline_soon: '⏰',
    task_assigned: '👤',
    info: 'ℹ️'
};

const TYPE_LABELS = {
    task_created: 'New task',
    task_updated: 'Task updated',
    task_deleted: 'Task removed',
    deadline_today: 'Due today',
    deadline_soon: 'Due soon',
    task_assigned: 'Assigned to you',
    info: 'Info'
};

const NotificationIcon = () => {
    const { notifications, unreadCount, markAsRead, markAllAsRead, clearAll } = useNotifications();
    const [open, setOpen] = useState(false);
    const dropdownRef = useRef(null);
    const navigate = useNavigate();

    useEffect(() => {
        function handleClickOutside(e) {
            if (dropdownRef.current && !dropdownRef.current.contains(e.target)) {
                setOpen(false);
            }
        }
        document.addEventListener('mousedown', handleClickOutside);
        return () => document.removeEventListener('mousedown', handleClickOutside);
    }, []);

    const handleNotificationClick = (n) => {
        markAsRead(n.id);
        if (n.link) {
            setOpen(false);
            navigate(n.link);
        }
    };

    const formatTime = (iso) => {
        const d = new Date(iso);
        const now = new Date();
        const diffMs = now - d;
        const diffMins = Math.floor(diffMs / 60000);
        if (diffMins < 1) return 'Just now';
        if (diffMins < 60) return `${diffMins}m ago`;
        const diffHours = Math.floor(diffMins / 60);
        if (diffHours < 24) return `${diffHours}h ago`;
        const diffDays = Math.floor(diffHours / 24);
        return diffDays === 1 ? 'Yesterday' : `${diffDays}d ago`;
    };

    return (
        <div className="notification-icon-wrapper" ref={dropdownRef}>
            <button
                type="button"
                className="notification-bell"
                onClick={() => setOpen(!open)}
                aria-label={`Notifications${unreadCount ? ` (${unreadCount} unread)` : ''}`}
            >
                <span className="bell-symbol">🔔</span>
                {unreadCount > 0 && (
                    <span className="notification-badge">{unreadCount > 99 ? '99+' : unreadCount}</span>
                )}
            </button>

            {open && (
                <div className="notification-dropdown">
                    <div className="notification-dropdown-header">
                        <span className="notification-dropdown-title">Notifications</span>
                        <div className="notification-dropdown-actions">
                            {unreadCount > 0 && (
                                <button type="button" className="notification-header-btn" onClick={markAllAsRead}>
                                    Mark all read
                                </button>
                            )}
                            {notifications.length > 0 && (
                                <button type="button" className="notification-header-btn" onClick={clearAll}>
                                    Clear all
                                </button>
                            )}
                        </div>
                    </div>

                    <div className="notification-list">
                        {notifications.length === 0 ? (
                            <div className="notification-empty">No notifications yet.</div>
                        ) : (
                            notifications.map((n) => (
                                <div
                                    key={n.id}
                                    className={`notification-item ${n.read ? 'read' : 'unread'}`}
                                    onClick={() => handleNotificationClick(n)}
                                    role="button"
                                    tabIndex={0}
                                    onKeyDown={(e) => e.key === 'Enter' && handleNotificationClick(n)}
                                >
                                    <span className="notification-item-icon">{TYPE_ICONS[n.type] || TYPE_ICONS.info}</span>
                                    <div className="notification-item-body">
                                        <span className="notification-item-title">{n.title}</span>
                                        {n.message && <span className="notification-item-message">{n.message}</span>}
                                        <span className="notification-item-time">{formatTime(n.createdAt)}</span>
                                    </div>
                                </div>
                            ))
                        )}
                    </div>
                </div>
            )}
        </div>
    );
};

export default NotificationIcon;
