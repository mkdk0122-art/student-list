import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const roleGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  
  // Check if user is authenticated first
  if (!authService.isLoggedIn()) {
    authService.redirectUrl = state.url;
    alert('You must be logged in to access this page.');
    router.navigate(['/login']);
    return false;
  }

  const requiredRoles = route.data['roles'] as string[];

  // If no roles specified, allow access (just require authentication)
  if (!requiredRoles || requiredRoles.length === 0) {
    alert('Access granted: no specific role required.');
    return true;
  }

  // Check if user has any of the required roles
  const hasAccess = authService.hasRole(requiredRoles);

  if (hasAccess) {
    return true;
  }

  // User doesn't have required role(s)
  router.navigate(['/unauthorized']);
  return false;
};