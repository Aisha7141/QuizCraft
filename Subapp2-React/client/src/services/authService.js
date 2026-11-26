// Talks to /api/auth on the API. Same style as progressService.js.

async function readResponse(response, fallbackMessage) {
  const body = await response.json().catch(() => null);

  if (!response.ok) {
    const fieldErrors = Object.fromEntries(
      Object.entries(body?.errors ?? {}).map(([field, messages]) => [
        field,
        Array.isArray(messages) ? messages : [String(messages)],
      ]),
    );
    const firstFieldError = Object.values(fieldErrors).flat()[0];
    const error = new Error(body?.detail ?? firstFieldError ?? fallbackMessage);
    error.fieldErrors = fieldErrors;
    throw error;
  }

  return body;
}

// Log in with username (or email).
// Returns { token, expiresAt, user: { id, userName, email, roles } }
export async function login(userName, password) {
  const response = await fetch('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ userName, password }),
  });

  return await readResponse(response, 'Could not log in. Please try again.');
}

// Register a normal user. The API returns the same auth response as login.
export async function register(userName, email, password, confirmPassword) {
  const response = await fetch('/api/auth/register', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ userName, email, password, confirmPassword }),
  });

  return await readResponse(response, 'Could not create your account. Please try again.');
}
