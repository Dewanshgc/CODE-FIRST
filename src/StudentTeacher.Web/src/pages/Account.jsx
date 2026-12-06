import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { ErrorMessage, FormInput } from '../components/Controls';
import { useAuth } from '../context/AuthContext';
import { Brand } from '../layouts/Shell';
import { register } from '../services/school';
import { errorText } from '../utils/errors';

export default function Account({ registration = false }) {
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const { signIn } = useAuth();
  const navigate = useNavigate();
  const { state } = useLocation();

  async function submit(event) {
    event.preventDefault();
    const input = Object.fromEntries(new FormData(event.currentTarget));
    if (!input.email.trim() || !input.password) {
      setError('Email and password are required.');
      return;
    }
    if (registration && input.password !== input.confirmPassword) {
      setError('Passwords must match.');
      return;
    }

    setBusy(true);
    setError('');
    try {
      if (registration) {
        await register(input);
        navigate('/login', { replace: true, state: { message: 'Account created. Sign in to continue.' } });
      } else {
        await signIn(input);
        navigate('/dashboard', { replace: true });
      }
    } catch (failure) {
      setError(errorText(failure));
    } finally {
      setBusy(false);
    }
  }

  return <main className="account"><section className="account-intro">
    <Brand /><h1>Student Teacher<br />Management System</h1>
    <p>Access academic records and manage your school account.</p>
  </section><section className="account-form">
    <h2>{registration ? 'Create your account' : 'Sign in'}</h2>
    {state?.message && <p className="success" role="status">{state.message}</p>}
    <ErrorMessage>{error}</ErrorMessage>
    <form onSubmit={submit}>
      {registration && <>
        <FormInput label="Name" id="name" required maxLength={100} autoComplete="name" />
        <FormInput label="Date of birth" id="dateOfBirth" required type="date" min="1900-01-01" max={new Date().toISOString().slice(0, 10)} />
        <label>Designation<select name="designation" required><option>Student</option><option>Teacher</option></select></label>
      </>}
      <FormInput label="Email" id="email" type="email" maxLength={254} autoComplete="email" />
      <FormInput label="Password" id="password" type="password" minLength={registration ? 8 : undefined} maxLength={128}
        autoComplete={registration ? 'new-password' : 'current-password'} />
      {registration && <FormInput label="Confirm password" id="confirmPassword" required type="password" maxLength={128} autoComplete="new-password" />}
      <button type="submit" className="primary" disabled={busy}>{registration ? 'Register' : 'Sign in'}</button>
    </form>
    <p>{registration ? <Link to="/login">Back to sign in</Link> : <Link to="/register">Create an account</Link>}</p>
  </section></main>;
}