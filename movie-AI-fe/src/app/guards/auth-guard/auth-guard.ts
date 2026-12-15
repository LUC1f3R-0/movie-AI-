import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../services/auth-service';
import { catchError, map, of } from 'rxjs';

export const authGuard: CanActivateFn = (route, state) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  return authService.me().pipe(

    map(() => true),

    catchError((error) => {

      console.log('AuthGuard received error:', error);

      if (error.status === 401) {

        return of(
          router.createUrlTree(['/login'], {
            queryParams: {
              returnUrl: state.url
            }
          })
        );

      }

      // Other failures should not be treated as authentication failures.
      // Replace this with your application's error-page handling.
      return of(false);

    })

  );
};