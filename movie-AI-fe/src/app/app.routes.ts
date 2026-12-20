import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Contact } from './pages/contact/contact';
import { About } from './pages/about/about';
import { Navbar } from './shared/navbar/navbar';
import { Login } from './pages/auth/login/login';
import { Register } from './pages/auth/register/register';
import { Movies } from './pages/movies/movies';
import { TvShows } from './pages/tv-shows/tv-shows';
import { authGuard } from './guards/auth-guard/auth-guard';
import { guestGuard } from './guards/guest-guard/guest-guard';
import { RolesType } from './Models/user-model';

export const routes: Routes = [

  // Public routes
  {
    path: '',
    component: Navbar,
    children: [
      { path: '', component: Home },
      { path: 'contact', component: Contact },
      { path: 'about', component: About },
      { path: 'movies', component: Movies },
      { path: 'shows', component: TvShows },
    ],
  },

  // Authentication
  {
    path: 'login',
    component: Login,
    canActivate: [guestGuard]
  },

  {
    path: 'register',
    component: Register
  },

  // Admin
  {
    path: 'admin/dashboard',
    data: { role: RolesType.Admin },
    canActivate: [authGuard],
    loadComponent: () =>
      import('./pages/dashboard/dashboard')
        .then(m => m.Dashboard)
  },
  {
    path: 'member/dashboard',
    data: { role: RolesType.Member },
    canActivate: [authGuard],
    loadComponent: () =>
      import('./pages/dashboard/dashboard')
        .then(m => m.Dashboard)
  }

];