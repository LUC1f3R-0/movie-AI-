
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
  console.log("request: ", request);
  return next(request).pipe(

    catchError((error: HttpErrorResponse) => {

      console.log('Default Error:', error.status);

      if (error.status !== 401 || isExcludedEndpoint) {
        console.log('Not eligible for refresh:', error.status);
        return throwError(() => error);
      }

      console.log('401 detected. Starting refresh...');

      return refreshCoordinator.refreshOnce().pipe(
        switchMap(() => {
          console.log('Refresh successful. Retrying original request.');
          return next(request);
        }),

        catchError((refreshError: unknown) => {
          console.log('Refresh failed:', refreshError);
          void router.navigateByUrl('/login');
          return throwError(() => refreshError);
        })
      );
    })
  );
};
