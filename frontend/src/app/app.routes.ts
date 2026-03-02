import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: '/documents', pathMatch: 'full' },
  {
    path: 'documents',
    loadComponent: () => import('./features/documents/components/document-list/document-list.component')
      .then(m => m.DocumentListComponent)
  }
];
