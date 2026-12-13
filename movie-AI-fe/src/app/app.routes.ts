import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Contact } from './pages/contact/contact';
import { About } from './pages/about/about';
import { Navbar } from './shared/navbar/navbar';
import { Login } from './pages/auth/login/login';
import { Register } from './pages/auth/register/register';
import { Movies } from './pages/movies/movies';
import { TvShows } from './pages/tv-shows/tv-shows';
import { Dashboard } from './pages/dashboard/dashboard';
import { authGuard } from './guards/auth-guard/auth-guard';
import { guestGuard } from './guards/guest-guard/guest-guard';

export const routes: Routes = [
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
  { path: 'login', component: Login, canActivate:[guestGuard] },
  { path: 'register', component: Register },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard').then(m => m.Dashboard)
  },  
];