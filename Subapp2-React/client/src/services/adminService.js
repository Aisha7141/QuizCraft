import { apiRequest } from './apiService';

const resources = new Set([
  'quizzes',
  'flashcards',
  'fillinblanks',
  'sortmatches',
  'materials',
  'tags',
]);

function resourcePath(resource) {
  if (!resources.has(resource)) {
    throw new Error(`Unsupported admin resource: ${resource}`);
  }
  return `/api/${resource}`;
}

export function getAdminItems(resource, token) {
  return apiRequest(resourcePath(resource), { token }, 'Could not load admin data.');
}

export function createAdminItem(resource, item, token) {
  return apiRequest(
    resourcePath(resource),
    { method: 'POST', body: item, token },
    'Could not create this item.',
  );
}

export function updateAdminItem(resource, id, item, token) {
  return apiRequest(
    `${resourcePath(resource)}/${encodeURIComponent(id)}`,
    { method: 'PUT', body: item, token },
    'Could not update this item.',
  );
}

export function deleteAdminItem(resource, id, token) {
  return apiRequest(
    `${resourcePath(resource)}/${encodeURIComponent(id)}`,
    { method: 'DELETE', token },
    'Could not delete this item.',
  );
}
