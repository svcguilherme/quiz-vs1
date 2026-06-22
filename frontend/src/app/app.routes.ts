import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'quizzes', pathMatch: 'full' },
  {
    path: 'quizzes',
    loadComponent: () => import('./pages/quiz-list/quiz-list.component'),
  },
  {
    path: 'quizzes/new',
    loadComponent: () => import('./pages/quiz-form/quiz-form.component'),
  },
  {
    path: 'quizzes/:id/edit',
    loadComponent: () => import('./pages/quiz-form/quiz-form.component'),
  },
  {
    path: 'sessions/new',
    loadComponent: () =>
      import('./pages/session-create/session-create.component'),
  },
  {
    path: 'sessions/:id/play',
    loadComponent: () =>
      import('./pages/session-play/session-play.component'),
  },
  {
    path: 'sessions/:id/results',
    loadComponent: () =>
      import('./pages/session-result/session-result.component'),
  },
  {
    path: 'questions',
    loadComponent: () =>
      import('./pages/question-search/question-search.component'),
  },
];
