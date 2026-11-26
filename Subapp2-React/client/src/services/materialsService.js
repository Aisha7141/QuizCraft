import { apiRequest } from './apiService';

export function getMaterials({ module, search, type } = {}) {
  const params = new URLSearchParams();
  if (module) params.set('module', module);
  if (search?.trim()) params.set('search', search.trim());
  if (type) params.set('type', type);

  const query = params.toString();
  return apiRequest(
    `/api/materials${query ? `?${query}` : ''}`,
    {},
    'Could not load learning materials.',
  );
function getErrorMessage(body, status) {
  if (body && typeof body === 'object') {
    if (typeof body.detail === 'string') return body.detail;
    if (typeof body.title === 'string') {
      const validationErrors = Object.values(body.errors ?? {}).flat();
      return validationErrors.length
        ? `${body.title}: ${validationErrors.join(' ')}`
        : body.title;
    }
    if (typeof body.message === 'string') return body.message;
  }

  return `Request failed (${status}). Please try again.`;
}

async function request(path, { token, ...options } = {}) {
  const headers = new Headers(options.headers);
  if (options.body) headers.set('Content-Type', 'application/json');
  if (token) headers.set('Authorization', `Bearer ${token}`);

  const response = await fetch(path, { ...options, headers });

  if (!response.ok) {
    const text = await response.text();
    let body;
    if (text) {
      try {
        body = JSON.parse(text);
      } catch {
        body = { detail: text };
      }
    }
    throw new Error(getErrorMessage(body, response.status));
  }

  if (response.status === 204) return null;
  return response.json();
}

export function getMaterials({ search = '', module = '', type = '' } = {}) {
  const params = new URLSearchParams();
  if (search.trim()) params.set('search', search.trim());
  if (module) params.set('module', module);
  if (type) params.set('type', type);

  const query = params.toString();
  return request(`/api/materials${query ? `?${query}` : ''}`);
}

export function createMaterial(material, token) {
  return request('/api/materials', {
    method: 'POST',
    token,
    body: JSON.stringify(material),
  });
}

export function updateMaterial(id, material, token) {
  return request(`/api/materials/${id}`, {
    method: 'PUT',
    token,
    body: JSON.stringify(material),
  });
}

export function deleteMaterial(id, token) {
  return request(`/api/materials/${id}`, {
    method: 'DELETE',
    token,
  });
}
