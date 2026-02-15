import React, { useEffect, useRef } from 'react';
import { taskService, initializeSignalR, addSignalRListener, removeSignalRListener } from '../../services/api';
import { useNotifications } from '../../context/NotificationContext';

/**
 * Runs once when user is on any private page: starts SignalR and adds notifications
 * for task created/updated/deleted, and adds deadline reminders from current tasks.
 */
const NotificationSetup = () => {
    const { addNotification, removeByType } = useNotifications();
    const listenerRef = useRef(null);

    useEffect(() => {
        // Ensure SignalR is started (no callbacks - we use addSignalRListener)
        initializeSignalR();

        const handlers = {
            onTaskCreated: (task) => {
                addNotification({
                    type: 'task_created',
                    title: 'New task created',
                    message: task?.Title ? `"${task.Title}"` : 'A new task was added.',
                    link: task?.Id ? `/tasks/${task.Id}` : '/tasks',
                    meta: { taskId: task?.Id }
                });
            },
            onTaskUpdated: (task) => {
                addNotification({
                    type: 'task_updated',
                    title: 'Task updated',
                    message: task?.Title ? `"${task.Title}"` : 'A task was updated.',
                    link: task?.Id ? `/tasks/${task.Id}` : '/tasks',
                    meta: { taskId: task?.Id }
                });
            },
            onTaskDeleted: (taskId) => {
                addNotification({
                    type: 'task_deleted',
                    title: 'Task removed',
                    message: 'A task was deleted.',
                    link: '/tasks',
                    meta: { taskId }
                });
            }
        };
        addSignalRListener(handlers);
        listenerRef.current = handlers;

        return () => {
            if (listenerRef.current) removeSignalRListener(listenerRef.current);
        };
    }, [addNotification]);

    useEffect(() => {
        let cancelled = false;

        const addDeadlineNotifications = (tasks) => {
            if (!Array.isArray(tasks) || tasks.length === 0) return;
            const now = new Date();
            const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
            const tomorrow = new Date(today);
            tomorrow.setDate(tomorrow.getDate() + 1);
            const in3Days = new Date(today);
            in3Days.setDate(in3Days.getDate() + 3);

            const toDate = (d) => new Date(d.getFullYear(), d.getMonth(), d.getDate());

            const dueToday = tasks.filter(t => {
                if (!t.DueDate || t.Status === 'Completed') return false;
                return toDate(new Date(t.DueDate)).getTime() === today.getTime();
            });
            const dueSoon = tasks.filter(t => {
                if (!t.DueDate || t.Status === 'Completed') return false;
                const due = toDate(new Date(t.DueDate));
                return due > today && due <= in3Days;
            });

            removeByType('deadline_today');
            removeByType('deadline_soon');
            if (dueToday.length > 0) {
                addNotification({
                    type: 'deadline_today',
                    title: dueToday.length === 1 ? 'Task due today' : `${dueToday.length} tasks due today`,
                    message: dueToday.length === 1 && dueToday[0].Title ? `"${dueToday[0].Title}"` : 'View your tasks.',
                    link: '/tasks',
                    meta: { count: dueToday.length }
                });
            }
            if (dueSoon.length > 0) {
                addNotification({
                    type: 'deadline_soon',
                    title: `${dueSoon.length} task(s) due in the next 3 days`,
                    message: 'Review your tasks to stay on track.',
                    link: '/tasks',
                    meta: { count: dueSoon.length }
                });
            }
        };

        taskService.getTasks()
            .then(res => {
                if (!cancelled) addDeadlineNotifications(res.data);
            })
            .catch(() => {});

        return () => { cancelled = true; };
    }, [addNotification, removeByType]);

    return null;
};

export default NotificationSetup;
