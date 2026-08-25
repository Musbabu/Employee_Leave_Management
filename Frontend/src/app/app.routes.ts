import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent) },
  { path: 'employee', loadComponent: () => import('./pages/employee/employee.component').then(m => m.EmployeeComponent), canActivate: [authGuard] },
  { path: 'manager', loadComponent: () => import('./pages/manager/manager.component').then(m => m.ManagerComponent), canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
