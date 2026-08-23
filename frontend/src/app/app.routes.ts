import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'auth',
    loadComponent: () => import('./features/auth/auth').then((m) => m.AuthComponent),
  },
  {
    path: '',
    loadComponent: () =>
      import('./shared/layouts/feature-layout').then((m) => m.FeatureLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'categories' },
      {
        path: 'categories',
        loadComponent: () =>
          import('./features/categories/category-list').then((m) => m.CategoryListComponent),
      },
      {
        path: 'categories/:id/flashcards',
        loadComponent: () =>
          import('./features/flashcards/flashcard-list').then((m) => m.FlashcardListComponent),
      },
      {
        path: 'categories/:id/flashcards/new',
        loadComponent: () =>
          import('./features/flashcards/flashcard-form').then((m) => m.FlashcardFormComponent),
      },
      {
        path: 'flashcards/:id/edit',
        loadComponent: () =>
          import('./features/flashcards/flashcard-form').then((m) => m.FlashcardFormComponent),
      },
      {
        path: 'study',
        loadComponent: () =>
          import('./features/study/study-mode').then((m) => m.StudyModeComponent),
      },
      {
        path: 'learning-plans',
        loadComponent: () =>
          import('./features/learning-plans/learning-plan-list').then(
            (m) => m.LearningPlanListComponent,
          ),
      },
      {
        path: 'learning-plans/:id',
        loadComponent: () =>
          import('./features/learning-plans/learning-plan-detail').then(
            (m) => m.LearningPlanDetailComponent,
          ),
      },
    ],
  },
];
