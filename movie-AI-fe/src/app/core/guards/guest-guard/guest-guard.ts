import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth-service';
import { redirectByRole } from '../../../core/utils/role-redirect';

export const guestGuard: CanActivateFn = () => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const user = authService.currentUser();

  if (user) {
    return redirectByRole(router, user);
  }

  return true;
};