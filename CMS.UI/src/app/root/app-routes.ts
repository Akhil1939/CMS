import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthLayout } from '../layout/auth-layout/auth-layout';
import { Login } from '../pages/authentication/login/login';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full'},
  {
    path: '',
    component: AuthLayout,
    children: [
      {path: '', component: Login}
    ]
  }
];


