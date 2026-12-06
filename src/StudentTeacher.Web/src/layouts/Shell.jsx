import { NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function Brand() {
  return <div className="brand"><span aria-hidden="true">S</span><strong>School Workspace</strong></div>;
}

export function Navbar() {
  const { user, signOut } = useAuth();
  const navigate = useNavigate();
  return <header className="navbar"><Brand /><div className="actions">
    <span className="role">{user.role}</span>
    <button onClick={() => { signOut(); navigate('/login', { replace: true }); }}>Log out</button>
  </div></header>;
}

export function Sidebar() {
  return <nav className="sidebar" aria-label="Main navigation">
    <NavLink to="/dashboard">Dashboard</NavLink>
    <NavLink to="/records">Academic records</NavLink>
    <NavLink to="/profile">My profile</NavLink>
  </nav>;
}

export default function Shell() {
  return <><Navbar /><div className="workspace"><Sidebar /><main><Outlet /></main></div></>;
}