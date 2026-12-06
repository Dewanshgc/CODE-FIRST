import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import App from '../App';
import { api } from '../api/client';

jest.mock('../api/client', () => ({
  api: { post: jest.fn(), get: jest.fn() },
  setAccessToken: jest.fn(),
  setExpiryHandler: jest.fn()
}));

function renderApp(path = '/login') {
  render(<MemoryRouter initialEntries={[path]}><App /></MemoryRouter>);
}

async function submit() {
  const user = userEvent.setup();
  await user.type(screen.getByLabelText('Email'), 'student@example.test');
  await user.type(screen.getByLabelText('Password'), 'example-password');
  await user.click(screen.getByRole('button', { name: 'Sign in' }));
}

beforeEach(() => jest.resetAllMocks());

test('shows labeled email and password inputs', () => {
  renderApp();
  expect(screen.getByLabelText('Email')).toHaveAttribute('type', 'email');
  expect(screen.getByLabelText('Password')).toHaveAttribute('type', 'password');
});

test('submits credentials and opens the dashboard on success', async () => {
  api.post.mockResolvedValue({ data: { user: { role: 'Student', name: 'Anna' }, accessToken: 'test',
    expiresAtUtc: new Date(Date.now() + 60000).toISOString() } });
  api.get.mockResolvedValue({ data: { items: [], total: 0, pageSize: 10 } });
  renderApp();
  await submit();
  expect(api.post).toHaveBeenCalledWith('/auth/login', { email: 'student@example.test', password: 'example-password' });
  expect(await screen.findByRole('heading', { name: 'Student dashboard' })).toBeInTheDocument();
});

test('shows an authentication failure returned by the API', async () => {
  api.post.mockRejectedValue({ response: { status: 401, data: { detail: 'Invalid email or password.' } } });
  renderApp();
  await submit();
  expect(await screen.findByRole('alert')).toHaveTextContent('Invalid email or password.');
});

test('validates missing credentials before calling the API', async () => {
  renderApp();
  await userEvent.setup().click(screen.getByRole('button', { name: 'Sign in' }));
  expect(screen.getByRole('alert')).toHaveTextContent('Email and password are required.');
  expect(api.post).not.toHaveBeenCalled();
});

test('redirects anonymous visitors away from the profile', async () => {
  renderApp('/profile');
  expect(await screen.findByRole('heading', { name: 'Sign in' })).toBeInTheDocument();
});