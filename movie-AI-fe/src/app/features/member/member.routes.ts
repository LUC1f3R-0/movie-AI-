import { Routes } from "@angular/router";

export const MEMBER_ROUTES: Routes = [

  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard').then(m=>m.Dashboard)
  }
  
];