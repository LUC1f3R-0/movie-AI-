import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth-service';
import { redirectByRole } from '../../../core/utils/role-redirect';
import { RolesType } from '../../../shared/Models/user-model';

export const authGuard: CanActivateFn = (route) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const user = authService.currentUser();

  if (!user) {
    return router.createUrlTree(['/login']);
  }

  const requiredRole = route.data['role'] as RolesType | undefined;

  if (requiredRole !== undefined && user.role !== requiredRole) {
    return redirectByRole(router, user);
  }

  return true;
};