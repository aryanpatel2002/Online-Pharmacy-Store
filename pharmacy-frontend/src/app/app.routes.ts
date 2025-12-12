import { Routes } from '@angular/router';

import { HomeComponent } from './pages/home/home';
import { LoginComponent } from './pages/login/login';
import { RegisterComponent } from './pages/register/register';
import { CartComponent } from './pages/cart/cart';
import { UploadPrescriptionComponent } from './pages/upload-prescription/upload-prescription';
import { ProfileComponent } from './pages/profile/profile';
import { AdminDashboardComponent } from './pages/admin-dashboard/admin-dashboard';
import { PharmacistDashboardComponent } from './pages/pharmacist-dashboard/pharmacist-dashboard';
import { AuthGuard } from './core/guards/auth-guard';
import { RoleGuard } from './core/guards/role-guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'home', component: HomeComponent, canActivate: [AuthGuard] },
  { path: 'cart', component: CartComponent, canActivate: [AuthGuard] },
  { path: 'upload-prescription', component: UploadPrescriptionComponent, canActivate: [AuthGuard] },
  { path: 'profile', component: ProfileComponent, canActivate: [AuthGuard] },
  {
    path: 'admin',
    component: AdminDashboardComponent,
    canActivate: [RoleGuard],
    data: { roles: ['Admin'] },
  },
  {
    path: 'pharmacist',
    component: PharmacistDashboardComponent,
    canActivate: [RoleGuard],
    data: { roles: ['Pharmacist'] },
  },
  { path: '**', redirectTo: '/login' }
];
