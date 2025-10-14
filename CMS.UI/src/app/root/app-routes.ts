import { Routes } from '@angular/router';
import { AuthLayout } from '../layout/auth-layout/auth-layout';
import { Login } from '../pages/authentication/login/login';
import { Register } from '../pages/authentication/register/register';
import { entryGuard } from '../core/guards/entry-guard';
import { Dashboard } from '../pages/dashboard/dashboard';
import { MainLayout } from '../layout/main-layout/main-layout';
import { Menu } from '../pages/menu/menu';
import { CustomerMenu } from '../pages/customer-menu/customer-menu';
import { UserMenuLayout } from '../layout/user-menu-layout/user-menu-layout';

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
    path: '',
    component: MainLayout,
    children: [
      {path: 'dashboard', component: Dashboard},
      {path: 'menu', component: Menu},
    ]
  },
  {
    path: '',
    component: UserMenuLayout,
    children: [
      {path: 'user-menu', component: CustomerMenu}
    ]
  },
];


