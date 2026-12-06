import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { ProtectedRoute, RoleProtectedRoute } from '../routes/Guards';

jest.mock('../context/AuthContext', () => ({ useAuth: jest.fn() }));

function visit(path, role) {
  useAuth.mockReturnValue({ user: { role } });
  render(<MemoryRouter initialEntries={[path]}><Routes>
    <Route element={<ProtectedRoute />}>
      <Route path="/profile" element={<h1>Profile</h1>} />
      <Route element={<RoleProtectedRoute role="Teacher" />}>
        <Route path="/records/new" element={<h1>New record</h1>} />
      </Route>
    </Route>
    <Route path="/unauthorized" element={<h1>Access denied</h1>} />
  </Routes></MemoryRouter>);
}

test('allows signed-in students to visit the profile', () => {
  visit('/profile', 'Student');
  expect(screen.getByRole('heading', { name: 'Profile' })).toBeInTheDocument();
});

test('redirects students away from teacher-only routes', () => {
  visit('/records/new', 'Student');
  expect(screen.getByRole('heading', { name: 'Access denied' })).toBeInTheDocument();
});