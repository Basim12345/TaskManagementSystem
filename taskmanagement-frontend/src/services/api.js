import axios from 'axios';
import * as signalR from '@microsoft/signalr';

const API_URL = 'http://localhost:5000/api';

// Create axios instance
const api = axios.create({
  baseURL: API_URL,
  headers: { 'Content-Type': 'application/json' }
});

// Request interceptor
api.interceptors.request.use(
  config => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

// Response interceptor
api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      console.log('Unauthorized - clearing storage');
      localStorage.clear();
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// SignalR Connection - supports multiple listeners (e.g. TaskList + Notification center)
let connection = null;
const signalRListeners = [];

function ensureSignalRConnection() {
  if (connection) return connection;
  const token = localStorage.getItem('token');
  if (!token) {
    console.log('No token available for SignalR');
    return null;
  }
  connection = new signalR.HubConnectionBuilder()
    .withUrl('http://localhost:5000/taskHub', { accessTokenFactory: () => token })
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Information)
    .build();

  connection.on('TaskCreated', (task) => signalRListeners.forEach(l => l.onTaskCreated?.(task)));
  connection.on('TaskUpdated', (task) => signalRListeners.forEach(l => l.onTaskUpdated?.(task)));
  connection.on('TaskDeleted', (taskId) => signalRListeners.forEach(l => l.onTaskDeleted?.(taskId)));

  connection.start()
    .then(() => console.log('✓ SignalR Connected'))
    .catch(err => console.error('SignalR Error:', err));
  return connection;
}

/** Register a listener for SignalR task events. Call ensureSignalRConnection or initializeSignalR first. */
export function addSignalRListener(handlers) {
  signalRListeners.push(handlers);
}

export function removeSignalRListener(handlers) {
  const i = signalRListeners.indexOf(handlers);
  if (i !== -1) signalRListeners.splice(i, 1);
}

/** Initialize SignalR: pass callbacks to register them and start the connection. */
export const initializeSignalR = (onTaskCreated, onTaskUpdated, onTaskDeleted) => {
  if (onTaskCreated || onTaskUpdated || onTaskDeleted) {
    addSignalRListener({
      onTaskCreated: onTaskCreated ?? (() => {}),
      onTaskUpdated: onTaskUpdated ?? (() => {}),
      onTaskDeleted: onTaskDeleted ?? (() => {})
    });
  }
  return ensureSignalRConnection();
};

export const stopSignalR = () => {
  if (connection) {
    connection.stop();
    connection = null;
  }
  signalRListeners.length = 0;
};

export const getSignalRConnectionState = () => {
  if (!connection) return 'Disconnected';
  
  const states = {
    [signalR.HubConnectionState.Connected]: 'Connected',
    [signalR.HubConnectionState.Connecting]: 'Connecting',
    [signalR.HubConnectionState.Disconnected]: 'Disconnected',
    [signalR.HubConnectionState.Disconnecting]: 'Disconnecting',
    [signalR.HubConnectionState.Reconnecting]: 'Reconnecting'
  };
  
  return states[connection.state] || 'Unknown';
};

// Auth Services
export const authService = {
  login: (credentials) => api.post('/auth/login', credentials),
  register: (userData) => api.post('/auth/register', userData)
};

// Task Services
export const taskService = {
  getTasks: () => api.get('/tasks'),
  getTask: (id) => api.get(`/tasks/${id}`),
  createTask: (data) => api.post('/tasks', data),
  updateTask: (id, data) => api.put(`/tasks/${id}`, data),
  deleteTask: (id) => api.delete(`/tasks/${id}`),
  getStatistics: () => api.get('/tasks/statistics'),
  searchAndFilter: (searchTerm, status, priority, category) => {
    const params = new URLSearchParams();
    if (searchTerm) params.append('searchTerm', searchTerm);
    if (status && status !== 'All') params.append('status', status);
    if (priority && priority !== 'All') params.append('priority', priority);
    if (category) params.append('category', category);
    return api.get(`/tasks/search-filter?${params.toString()}`);
  },
  exportJson: () => api.get('/tasks/export', { responseType: 'blob' }),
  exportCsv: () => api.get('/tasks/export/csv', { responseType: 'blob' }),
  importTasks: (tasks) => api.post('/tasks/import', tasks)
};

// User Services
export const userService = {
  getProfile: () => api.get('/user/profile'),
  getAllUsers: () => api.get('/user/all')
};

// Analytics Services (Admin only)
export const analyticsService = {
  getOverview: () => api.get('/analytics/overview'),
  getUserPerformance: () => api.get('/analytics/user-performance'),
  getTaskTrend: (days = 30) => api.get(`/analytics/task-trend?days=${days}`)
};

export default api;
















// import axios from 'axios';
// import * as signalR from '@microsoft/signalr';

// const API_URL = 'http://localhost:5000/api';

// // Create axios instance
// const api = axios.create({
//   baseURL: API_URL,
//   headers: { 'Content-Type': 'application/json' }
// });

// // Request interceptor
// api.interceptors.request.use(config => {
//   const token = localStorage.getItem('token');
//   if (token) {
//     config.headers.Authorization = `Bearer ${token}`;
//   }
//   return config;
// });

// // Response interceptor
// api.interceptors.response.use(
//   response => response,
//   error => {
//     if (error.response?.status === 401) {
//       localStorage.clear();
//       window.location.href = '/login';
//     }
//     return Promise.reject(error);
//   }
// );

// // SignalR Connection
// let connection = null;

// export const initializeSignalR = (onTaskCreated, onTaskUpdated, onTaskDeleted) => {
//   const token = localStorage.getItem('token');
  
//   connection = new signalR.HubConnectionBuilder()
//     .withUrl('http://localhost:5000/taskHub', {
//       accessTokenFactory: () => token
//     })
//     .withAutomaticReconnect()
//     .configureLogging(signalR.LogLevel.Information)
//     .build();

//   connection.on('TaskCreated', (task) => {
//     console.log('SignalR: Task created', task);
//     onTaskCreated(task);
//   });

//   connection.on('TaskUpdated', (task) => {
//     console.log('SignalR: Task updated', task);
//     onTaskUpdated(task);
//   });

//   connection.on('TaskDeleted', (taskId) => {
//     console.log('SignalR: Task deleted', taskId);
//     onTaskDeleted(taskId);
//   });

//   connection.start()
//     .then(() => {
//       console.log('✓ SignalR Connected');
//     })
//     .catch(err => {
//       console.error('SignalR Connection Error:', err);
//     });

//   connection.onreconnecting(() => {
//     console.log('SignalR Reconnecting...');
//   });

//   connection.onreconnected(() => {
//     console.log('✓ SignalR Reconnected');
//   });

//   connection.onclose(() => {
//     console.log('SignalR Disconnected');
//   });

//   return connection;
// };

// export const stopSignalR = () => {
//   if (connection) {
//     connection.stop();
//     console.log('SignalR Connection Stopped');
//   }
// };

// export const getSignalRConnectionState = () => {
//   if (!connection) return 'Disconnected';
  
//   const states = {
//     [signalR.HubConnectionState.Connected]: 'Connected',
//     [signalR.HubConnectionState.Connecting]: 'Connecting',
//     [signalR.HubConnectionState.Disconnected]: 'Disconnected',
//     [signalR.HubConnectionState.Disconnecting]: 'Disconnecting',
//     [signalR.HubConnectionState.Reconnecting]: 'Reconnecting'
//   };
  
//   return states[connection.state] || 'Unknown';
// };

// // Auth Services
// export const authService = {
//   login: (credentials) => api.post('/auth/login', credentials),
//   register: (userData) => api.post('/auth/register', userData)
// };

// // Task Services
// export const taskService = {
//   getTasks: () => api.get('/tasks'),
//   getTask: (id) => api.get(`/tasks/${id}`),
//   createTask: (data) => api.post('/tasks', data),
//   updateTask: (id, data) => api.put(`/tasks/${id}`, data),
//   deleteTask: (id) => api.delete(`/tasks/${id}`),
//   getStatistics: () => api.get('/tasks/statistics'),
//   searchAndFilter: (searchTerm, status, priority, category) => {
//     const params = new URLSearchParams();
//     if (searchTerm) params.append('searchTerm', searchTerm);
//     if (status && status !== 'All') params.append('status', status);
//     if (priority && priority !== 'All') params.append('priority', priority);
//     if (category) params.append('category', category);
//     return api.get(`/tasks/search-filter?${params.toString()}`);
//   },
//   exportJson: () => api.get('/tasks/export', { responseType: 'blob' }),
//   exportCsv: () => api.get('/tasks/export/csv', { responseType: 'blob' }),
//   importTasks: (tasks) => api.post('/tasks/import', tasks)
// };

// // User Services
// export const userService = {
//   getProfile: () => api.get('/user/profile'),
//   getAllUsers: () => api.get('/user/all')
// };

// export default api;