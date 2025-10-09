import { Routes } from '@angular/router';
import { AuthLayout } from '../layout/auth-layout/auth-layout';
import { Login } from '../pages/authentication/login/login';
import { Register } from '../pages/authentication/register/register';
import { entryGuard } from '../core/guards/entry-guard';
import { Dashboard } from '../pages/dashboard/dashboard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full'},
  {
    path: '',
    component: AuthLayout,
    canActivate: [entryGuard],
    children: [
      {path: 'login', component: Login},
      {path: 'register', component: Register}
    ]
  },
  {
    path: 'dashboard',
    component: Dashboard
  }
];


