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
}
