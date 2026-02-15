import React from 'react';
import { Navigate, Outlet } from 'react-router-dom';

const PrivateRoute = () => {
    const token = localStorage.getItem('token');
    if (!token) return <Navigate to="/login" replace />;
    return <Outlet />;
};

export default PrivateRoute;











//import React from 'react';
//import { Navigate } from 'react-router-dom';

//const PrivateRoute = ({ children }) => {
//    const token = localStorage.getItem('token');

//    if (!token) {
//        return <Navigate to="/login" replace />;
//    }

//    return children;
//};

//export default PrivateRoute;

















// import React from 'react';
// import { Navigate } from 'react-router-dom';

// const PrivateRoute = ({ children }) => {
//   const token = localStorage.getItem('token');

//   if (!token) {
//     return <Navigate to="/login" replace />;
//   }

//   return children;
// };

// export default PrivateRoute;