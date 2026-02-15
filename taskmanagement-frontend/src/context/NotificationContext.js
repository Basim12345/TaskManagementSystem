import React, { createContext, useContext, useState, useCallback } from 'react';

const NotificationContext = createContext(null);

const MAX_NOTIFICATIONS = 100;

export function NotificationProvider({ children }) {
    const [notifications, setNotifications] = useState([]);

    const addNotification = useCallback(({ type, title, message, link = null, meta = {} }) => {
        const id = `notif-${Date.now()}-${Math.random().toString(36).slice(2, 9)}`;
        setNotifications(prev => {
            const next = [{ id, type, title, message, link, meta, read: false, createdAt: new Date().toISOString() }, ...prev];
            return next.slice(0, MAX_NOTIFICATIONS);
        });
        return id;
    }, []);

    const markAsRead = useCallback((id) => {
        setNotifications(prev => prev.map(n => n.id === id ? { ...n, read: true } : n));
    }, []);

    const markAllAsRead = useCallback(() => {
        setNotifications(prev => prev.map(n => ({ ...n, read: true })));
    }, []);

    const removeNotification = useCallback((id) => {
        setNotifications(prev => prev.filter(n => n.id !== id));
    }, []);

    const clearAll = useCallback(() => {
        setNotifications([]);
    }, []);

    const removeByType = useCallback((type) => {
        setNotifications(prev => prev.filter(n => n.type !== type));
    }, []);

    const unreadCount = notifications.filter(n => !n.read).length;

    const value = {
        notifications,
        unreadCount,
        addNotification,
        markAsRead,
        markAllAsRead,
        removeNotification,
        removeByType,
        clearAll
    };

    return (
        <NotificationContext.Provider value={value}>
            {children}
        </NotificationContext.Provider>
    );
}

export function useNotifications() {
    const ctx = useContext(NotificationContext);
    if (!ctx) throw new Error('useNotifications must be used within NotificationProvider');
    return ctx;
}
