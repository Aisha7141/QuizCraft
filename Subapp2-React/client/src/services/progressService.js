import { apiRequest } from './apiService';

// Fetches logged-in user's module progress from the API.
export async function getProgress(token) {
  return apiRequest('/api/progress', { token }, 'Could not load module progress.');
}

export async function getAttempts(token) {
  return apiRequest('/api/progress/attempts', { token }, 'Could not load quiz history.');
}