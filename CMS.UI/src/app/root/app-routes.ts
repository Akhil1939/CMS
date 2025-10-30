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
import { Table } from '../pages/table/table';
import { CustomerTable } from '../pages/customer-table/customer-table';
import { ROUTE_CONSTANT } from '../shared/constants';

export const routes: Routes = [
  { path: '', redirectTo: ROUTE_CONSTANT.LOGIN, pathMatch: 'full'},
  {
    path: '',
    component: AuthLayout,
    canActivate: [entryGuard],
    children: [
      {path: ROUTE_CONSTANT.LOGIN, component: Login},
      {path: ROUTE_CONSTANT.REGISTER, component: Register}
    ]
  },
  {
    path: '',
    component: MainLayout,
    children: [
      {path: ROUTE_CONSTANT.DASHBOARD, component: Dashboard},
      {path: ROUTE_CONSTANT.MENU, component: Menu},
      {path: ROUTE_CONSTANT.TABLE, component: Table},
    ]
  },
  {
    path: '',
    component: UserMenuLayout,
    children: [
      {path: ROUTE_CONSTANT.USER_MENU, component: CustomerMenu},
      {path: ROUTE_CONSTANT.USER_TABLE, component: CustomerTable}
    ]
  },
];


