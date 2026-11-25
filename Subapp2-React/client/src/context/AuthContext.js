import { createContext, useContext } from 'react';

// Shared "memory" for who is logged in. Filled by AuthProvider.
export const AuthContext = createContext(null);

// Any component can call useAuth() to read the login, or to log in and out
export function useAuth() {
  return useContext(AuthContext);
}