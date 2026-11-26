import { useState } from 'react';
import { AuthContext } from './AuthContext';
import { login as loginRequest, register as registerRequest } from '../services/authService';

// The login is saved in the browser, so the user stays logged in after a refresh
const STORAGE_KEY = 'quizcraft-auth';

// Reads a saved login. Returns null if there is none, or if the token has expired.
function readSavedAuth() {
  try {
    const saved = JSON.parse(localStorage.getItem(STORAGE_KEY));
    if (saved && new Date(saved.expiresAt) > new Date()) {
      return saved;
    }
  } catch {
    // Broken data in the browser: start as a guest
  }
  return null;
}

// Wraps the whole app and gives every page access to the login
function AuthProvider({ children }) {
  // { token, expiresAt, user } when logged in, null for guests
  const [auth, setAuth] = useState(readSavedAuth);

  async function login(userName, password) {
    const result = await loginRequest(userName, password);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(result));
    setAuth(result);
  }

  async function register(userName, email, password, confirmPassword) {
    const result = await registerRequest(userName, email, password, confirmPassword);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(result));
    setAuth(result);
  }

  function logout() {
    localStorage.removeItem(STORAGE_KEY);
    setAuth(null);
  }

  const value = {
    token: auth?.token ?? null,
    user: auth?.user ?? null,
    isLoggedIn: auth !== null,
    isAdmin: auth?.user.roles.includes('Admin') ?? false,
    login,
    register,
    logout,
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export default AuthProvider;
