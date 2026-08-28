import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { authService } from '../../services/api';
import ThemeToggle from '../Layout/ThemeToggle';
import './Auth.css';

const Login = () => {
    const [formData, setFormData] = useState({ email: '', password: '' });
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleChange = (e) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError('');
        setLoading(true);

        try {
            console.log('Attempting login with:', formData.email);
            const response = await authService.login(formData);

            console.log('Login response:', response);
            console.log('Response data:', response.data);

            // Extract token - check multiple possible locations
            const token = response.data.Token || response.data.token;
            const userData = {
                UserId: response.data.UserId || response.data.userId,
                Email: response.data.Email || response.data.email,
                FirstName: response.data.FirstName || response.data.firstName,
                LastName: response.data.LastName || response.data.lastName,
                Roles: response.data.Roles || response.data.roles || []
            };

            if (!token) {
                console.error('No token in response:', response.data);
                setError('Login failed - no token received');
                setLoading(false);
                return;
            }

            console.log('Saving token:', token);
            console.log('Saving user data:', userData);

            // Save to localStorage
            localStorage.setItem('token', token);
            localStorage.setItem('user', JSON.stringify(userData));

            // Verify storage
            const savedToken = localStorage.getItem('token');
            const savedUser = localStorage.getItem('user');

            console.log('Verified token saved:', savedToken);
            console.log('Verified user saved:', savedUser);

            if (!savedToken) {
                setError('Failed to save authentication data');
                setLoading(false);
                return;
            }

            // Navigate to dashboard
            console.log('Navigating to dashboard...');
            navigate('/dashboard', { replace: true });

        } catch (err) {
            console.error('Login error:', err);
            console.error('Error response:', err.response);

            const errorMessage = err.response?.data?.message
                || err.response?.data?.Message
                || 'Login failed. Please check your credentials.';

            setError(errorMessage);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="auth-container">
            <ThemeToggle floating />
            <div className="auth-card">
                <h2>Login to Task Management</h2>
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Email</label>
                        <input
                            type="email"
                            name="email"
                            value={formData.email}
                            onChange={handleChange}
                            required
                            placeholder="Enter your email"
                            autoComplete="email"
                        />
                    </div>
                    <div className="form-group">
                        <label>Password</label>
                        <input
                            type="password"
                            name="password"
                            value={formData.password}
                            onChange={handleChange}
                            required
                            placeholder="Enter your password"
                            autoComplete="current-password"
                        />
                    </div>
                    {error && <div className="error">❌ {error}</div>}
                    <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
                        {loading ? 'Logging in...' : 'Login'}
                    </button>
                </form>
                <p className="auth-link">
                    Don't have an account? <Link to="/register">Register here</Link>
                </p>
                <div className="demo-credentials">
                    <p><strong>Demo Credentials:</strong></p>
                    <p>Admin: admin@taskmanagement.com / Admin@123</p>
                    <p>User: user@taskmanagement.com / User@123</p>
                </div>
            </div>
        </div>
    );
};

export default Login;










//import React, { useState } from 'react';
//import { useNavigate, Link } from 'react-router-dom';
//import { authService } from '../../services/api';
//import './Auth.css';

//const Login = () => {
//    const [formData, setFormData] = useState({ email: '', password: '' });
//    const [error, setError] = useState('');
//    const [loading, setLoading] = useState(false);
//    const navigate = useNavigate();

//    const handleChange = (e) => {
//        setFormData({ ...formData, [e.target.name]: e.target.value });
//    };

//    const handleSubmit = async (e) => {
//        e.preventDefault();
//        setError('');
//        setLoading(true);

//        try {
//            const response = await authService.login(formData);
//            const { Token, ...userData } = response.data;

//            localStorage.setItem('token', Token);
//            localStorage.setItem('user', JSON.stringify(userData));

//            navigate('/dashboard');
//        } catch (err) {
//            setError(err.response?.data?.message || 'Login failed. Please check your credentials.');
//        } finally {
//            setLoading(false);
//        }
//    };

//    return (
//        <div className="auth-container">
//            <div className="auth-card">
//                <h2>Login to Task Management</h2>
//                <form onSubmit={handleSubmit}>
//                    <div className="form-group">
//                        <label>Email</label>
//                        <input
//                            type="email"
//                            name="email"
//                            value={formData.email}
//                            onChange={handleChange}
//                            required
//                            placeholder="Enter your email"
//                        />
//                    </div>
//                    <div className="form-group">
//                        <label>Password</label>
//                        <input
//                            type="password"
//                            name="password"
//                            value={formData.password}
//                            onChange={handleChange}
//                            required
//                            placeholder="Enter your password"
//                        />
//                    </div>
//                    {error && <div className="error">{error}</div>}
//                    <button type="submit" className="btn btn-primary btn-block" disabled={loading}>
//                        {loading ? 'Logging in...' : 'Login'}
//                    </button>
//                </form>
//                <p className="auth-link">
//                    Don't have an account? <Link to="/register">Register here</Link>
//                </p>
//                <div className="demo-credentials">
//                    <p><strong>Demo Credentials:</strong></p>
//                    <p>Admin: admin@taskmanagement.com / Admin@123</p>
//                    <p>User: user@taskmanagement.com / User@123</p>
//                </div>
//            </div>
//        </div>
//    );
//};

//export default Login;