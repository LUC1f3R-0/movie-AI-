import { Routes } from "@angular/router";

export const ADMIN_ROUTES: Routes = [

  {
    path: 'dashboard',
    loadComponent: ()=> import('./dashboard/dashboard').then(a => a.Dashboard)
  },
  {
    path: 'dashboard/content',
    loadComponent: () => import('./content/content').then(a => a.Content)
  },
];
