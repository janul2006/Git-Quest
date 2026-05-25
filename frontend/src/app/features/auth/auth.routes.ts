import { Routes } from '@angular/router';

import { authGuard } from '../../core/auth/auth.guard';
import { guestGuard } from '../../core/auth/guest.guard';

export const authRoutes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./login/login.page').then((m) => m.LoginPage)
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./register/register.page').then((m) => m.RegisterPage)
  },
  {
    path: 'session',
    canActivate: [authGuard],
    loadComponent: () => import('./session/session.page').then((m) => m.SessionPage)
  }
];
