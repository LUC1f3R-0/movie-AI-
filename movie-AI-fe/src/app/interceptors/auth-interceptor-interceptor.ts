
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthRefreshCoordinator } from '../services/auth-refresh-coordinator';
import { Router } from '@angular/router';

export const authInterceptorInterceptor: HttpInterceptorFn = (request, next) => {

  const refreshCoordinator = inject(AuthRefreshCoordinator);
  const router = inject(Router);

  const excludedEndpoints = [
    '/auth/login',
    '/auth/register',
    '/auth/refresh'
  ];

  const isExcludedEndpoint = excludedEndpoints.some(endpoint =>
    request.url.includes(endpoint)
  );
  return next(request).pipe(

    catchError((error: HttpErrorResponse) => {

      console.log("error", error.status);
      if (error.status !== 401 || isExcludedEndpoint) {
        return throwError(() => error);
      }

      return refreshCoordinator.refreshOnce().pipe(
        switchMap(() => {
          return next(request);
        }),

        catchError((refreshError: unknown) => {
          void router.navigateByUrl('/login');
          return throwError(() => refreshError);
        })
      );
    })
  );
};
