import { apiRequest } from './apiService';

export function getQuizRound(module, token) {
  return apiRequest(
    `/api/quizzes/play?module=${encodeURIComponent(module)}`,
    { token },
    'Could not load the quiz. Please try again.',
  );
}

export function submitQuiz(module, answers, token) {
  return apiRequest(
    '/api/quizzes/submit',
    { method: 'POST', token, body: { module, answers } },
    'Could not submit your quiz. Please try again.',
  );
}

export function getFlashcardRound(module, token) {
  return apiRequest(
    `/api/flashcards/play?module=${encodeURIComponent(module)}`,
    { token },
    'Could not load the flashcards. Please try again.',
  );
}

export function getFillInBlankRound(module, token) {
  return apiRequest(
    `/api/fillinblanks/play?module=${encodeURIComponent(module)}`,
    { token },
    'Could not load the fill-in-the-blank game. Please try again.',
  );
}

export function getSortMatchRound(module, token) {
  return apiRequest(
    `/api/sortmatches/play?module=${encodeURIComponent(module)}`,
    { token },
    'Could not load the matching game. Please try again.',
  );
}

export function getQuizAttempts(token) {
  return apiRequest(
    '/api/progress/attempts',
    { token },
    'Could not load your quiz history. Please try again.',
  );
}
