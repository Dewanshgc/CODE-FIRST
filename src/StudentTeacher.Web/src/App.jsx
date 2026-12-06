import { Link, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import Shell from './layouts/Shell';
import Account from './pages/Account';
import Records from './pages/Records';
import { EditRecord, RecordDetails, RecordForm } from './pages/Record';
import Profile from './pages/Profile';
import { ProtectedRoute, RoleProtectedRoute } from './routes/Guards';

function Message({ title, detail }) {
  return <section className="panel"><h1>{title}</h1><p>{detail}</p><Link to="/dashboard">Go to dashboard</Link></section>;
}

export default function App() {
  return <AuthProvider><Routes>
    <Route path="/" element={<Navigate to="/dashboard" replace />} />
    <Route path="/login" element={<Account key="login" />} />
    <Route path="/register" element={<Account key="registration" registration />} />
    <Route element={<ProtectedRoute />}><Route element={<Shell />}>
      <Route path="/dashboard" element={<Records key="dashboard" dashboard />} />
      <Route path="/records" element={<Records key="records" />} />
      <Route path="/records/:id" element={<RecordDetails />} />
      <Route path="/profile" element={<Profile />} />
      <Route path="/unauthorized" element={<Message title="Access denied" detail="This action requires a Teacher account." />} />
      <Route element={<RoleProtectedRoute role="Teacher" />}>
        <Route path="/records/new" element={<RecordForm />} />
        <Route path="/records/:id/edit" element={<EditRecord />} />
      </Route>
    </Route></Route>
    <Route path="*" element={<main><Message title="Page not found" detail="Check the address or return to the dashboard." /></main>} />
  </Routes></AuthProvider>;
}