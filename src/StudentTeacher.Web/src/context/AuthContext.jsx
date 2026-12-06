import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { setAccessToken, setExpiryHandler } from '../api/client';
import { login } from '../services/school';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [session, setSession] = useState(null);
  const signOut = useCallback(() => {
    setAccessToken(undefined);
    setSession(null);
  }, []);

  useEffect(() => {
    setExpiryHandler(signOut);
    return () => setExpiryHandler(() => {});
  }, [signOut]);

  useEffect(() => {
    if (!session) return;
    const timeout = setTimeout(signOut, Math.max(0, Date.parse(session.expiresAtUtc) - Date.now()));
    return () => clearTimeout(timeout);
  }, [session, signOut]);

  async function signIn(values) {
    const result = await login(values);
    setAccessToken(result.accessToken);
    setSession(result);
  }

  return <AuthContext.Provider value={{ user: session?.user, signIn, signOut }}>{children}</AuthContext.Provider>;
}

export function useAuth() { return useContext(AuthContext); }