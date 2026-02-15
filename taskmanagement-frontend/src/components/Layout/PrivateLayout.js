import React from 'react';
import { Outlet } from 'react-router-dom';
import { NotificationProvider } from '../../context/NotificationContext';
import NotificationSetup from '../Notifications/NotificationSetup';

/**
 * Wraps all private routes with NotificationProvider and runs NotificationSetup once
 * (SignalR + deadline notifications). Renders child route via Outlet.
 */
const PrivateLayout = () => (
    <NotificationProvider>
        <NotificationSetup />
        <Outlet />
    </NotificationProvider>
);

export default PrivateLayout;
