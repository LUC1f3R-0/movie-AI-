import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { Contact } from './features/contact/contact';
import { About } from './features/about/about';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { Movies } from './features/movies/movies';
import { TvShows } from './features/tv-shows/tv-shows';
import { authGuard } from './core/guards/auth-guard/auth-guard';
import { guestGuard } from './core/guards/guest-guard/guest-guard';
import { RolesType } from './shared/Models/user-model';
import { AdminLayout } from './layouts/admin-layout/admin-layout';
import { MemberLayout } from './layouts/member-layout/member-layout';
import { PublicLayout } from './layouts/public-layout/public-layout';

export const routes: Routes = [

  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', component: Home },
      { path: 'contact', component: Contact },
      { path: 'about', component: About },
      { path: 'movies', component: Movies },
      { path: 'shows', component: TvShows },
    ],
  },

  { path: 'login', component: Login, canActivate: [guestGuard] },

  { path: 'register', component: Register },

  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [authGuard],
    data: { role: RolesType.Admin },
    loadChildren: () => import('./features/admin/admin.routes').then(A => A.ADMIN_ROUTES)
  },
  {
    path: 'member',
    component: MemberLayout,
    canActivate: [authGuard],
    data: { role: RolesType.Member },
    loadChildren: () => import('./features/member/member.routes').then(M => M.MEMBER_ROUTES)
  },
  {
    path: '**',
    redirectTo: ''
  }
];