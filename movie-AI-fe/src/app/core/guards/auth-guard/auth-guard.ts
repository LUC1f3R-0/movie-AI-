import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { RolesType } from '../../../shared/Models/user-model';
import { catchError, map, of } from 'rxjs';

export const authGuard: CanActivateFn = (route, state) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const requiredRole = route.data['role'] as RolesType | undefined;

  return authService.me().pipe(

    map(user => {

      // Not authenticated
      if (!user) {
        return router.createUrlTree(['/login'], {
          queryParams: { returnUrl: state.url }
        });
      }

      // Authenticated, but wrong role
      if (requiredRole && user.role !== requiredRole) {

        if (user.role === RolesType.Admin) {
          return router.createUrlTree(['/admin/dashboard']);
        }

        return router.createUrlTree(['/member/dashboard']);
      }

      return true;
    }),

    catchError(() =>
      of(router.createUrlTree(['/login']))
    )
  );
};