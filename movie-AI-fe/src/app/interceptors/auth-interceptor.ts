import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthRefreshCoordinator } from '../services/auth-refresh-coordinator';
import { AuthErrorCodes } from '../core/constants/auth-error-codes';

interface ApiErrorResponse {
  message?: string;
  code?: string;
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const refreshCoordinator = inject(AuthRefreshCoordinator);

  // Endpoints that must never initiate a refresh.
  const excludedEndpoints = [
    '/auth/login',
    '/auth/register',
    '/auth/refresh'
  ];

  const requestPath = req.urlWithParams
    .split('?')[0]
    .replace(/\/+$/, '');

  const isExcludedEndpoint = excludedEndpoints.some(endpoint =>
    requestPath.endsWith(endpoint)
  );

  return next(req).pipe(

    catchError((error: HttpErrorResponse) => {

      const apiError = error.error as ApiErrorResponse | null;

      const refreshableCodes: string[] = [
        AuthErrorCodes.AccessTokenMissing,
        AuthErrorCodes.AccessTokenExpired
      ];

      const shouldRefresh =
        error.status === 401 &&
        refreshableCodes.includes(apiError?.code ?? '');

      // Ignore non-401 errors, unrelated 401 errors,
      // and excluded authentication endpoints.
      if (isExcludedEndpoint || !shouldRefresh) {
        return throwError(() => error);
      }

      console.log('Access token error:', apiError?.code);

      // Coordinate the refresh operation.
      return refreshCoordinator.refreshOnce().pipe(

        switchMap(() => {

          console.log('Refresh successful. Retrying original request.');

          // Retry the original request.
          return next(req);

        })

      );

    })

  );
};