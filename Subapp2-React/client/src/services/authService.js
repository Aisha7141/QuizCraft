// Talks to /api/auth on the API. Same style as progressService.js.

// Log in with username (or email) and password.
// Returns { token, expiresAt, user: { id, userName, email, roles } }
export async function login(userName, password) {
  const response = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ userName, password }),
  });

  if (!response.ok) {
    // When the login fails, the API sends { detail: "Wrong username or password." }
    const problem = await response.json().catch(() => null);
    throw new Error(problem?.detail ?? 'Could not log in. Please try again.');
  }

  return await response.json();
}