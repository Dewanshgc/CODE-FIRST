import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function ProtectedRoute() {
  return useAuth().user ? <Outlet /> : <Navigate to="/login" replace />;
}

export function RoleProtectedRoute({ role }) {
  return useAuth().user?.role === role ? <Outlet /> : <Navigate to="/unauthorized" replace />;
}