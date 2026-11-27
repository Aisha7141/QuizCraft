import { apiRequest } from './apiService';

// Log in with username (or email).
// Returns { token, expiresAt, user: { id, userName, email, roles } }
export function login(userName, password) {
  return apiRequest(
    '/api/auth/login',
    { method: 'POST', body: { userName, password } },
    'Could not log in. Please try again.',
  );
}

// Register a normal user. The API returns the same auth response as login.
export function register(userName, email, password, confirmPassword) {
  return apiRequest(
    '/api/auth/register',
    { method: 'POST', body: { userName, email, password, confirmPassword } },
    'Could not create your account. Please try again.',
  );
}
