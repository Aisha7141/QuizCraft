export async function apiRequest(path, { token, method = 'GET', body } = {}, fallbackMessage) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(path, {
    method,
    headers,
    ...(body === undefined ? {} : { body: JSON.stringify(body) }),
  });

  if (response.status === 204) return null;

  const payload = await response.json().catch(() => null);
  if (!response.ok) {
    const fieldErrors = Object.fromEntries(
      Object.entries(payload?.errors ?? {}).map(([field, messages]) => [
        field,
        Array.isArray(messages) ? messages : [String(messages)],
      ]),
    );
    const firstFieldError = Object.values(fieldErrors).flat().find(Boolean);
    const error = new Error(
      payload?.detail ?? firstFieldError ?? payload?.title ?? fallbackMessage ?? 'The request failed.',
    );
    error.fieldErrors = fieldErrors;
    throw error;
  }

  return payload;
}
