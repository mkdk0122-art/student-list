import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  // Public routes
  { 
    path: 'login', 
    loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent) 
  },
  { 
    path: 'register', 
    loadComponent: () => import('./components/register/register.component').then(m => m.RegisterComponent),
     canActivate: [authGuard, roleGuard],
    data: { roles: ['Staff', 'Admin'] } // Allow both Staff and Admin
  },

  // Protected routes
  { 
    path: 'dashboard', 
    loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [authGuard]
  },

  // Staff-only routes
  { 
    path: 'students', 
    loadComponent: () => import('./components/student-list/student-list.component').then(m => m.StudentListComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Staff', 'Admin'] } // Allow both Staff and Admin
  },
  { 
    path: 'students/add', 
    loadComponent: () => import('./components/student-form/student-form.component').then(m => m.StudentFormComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Staff', 'Admin'] }
  },
  { 
    path: 'students/edit/:id', 
    loadComponent: () => import('./components/student-form/student-form.component').then(m => m.StudentFormComponent),
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Staff', 'Admin'] }
  },

  // Profile route (protected but no specific role required)
  { 
    path: 'profile', 
    loadComponent: () => import('./components/profile/profile.component').then(m => m.ProfileComponent),
    canActivate: [authGuard]
  },

  // Attendance route (protected but no specific role required)
  { 
    path: 'attendance', 
    loadComponent: () => import('./components/attendance/attendance.component').then(m => m.AttendanceComponent),
    canActivate: [authGuard]
  },


  

  // Default redirects
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: '**', redirectTo: '/dashboard' }
];