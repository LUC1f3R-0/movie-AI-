import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthRefreshCoordinator } from '../services/auth-refresh-coordinator';
import { AuthService } from '../services/auth-service';
import { AuthErrorCodes } from '../../core/constants/auth-error-codes';

interface ApiErrorResponse {
  message?: string;
  code?: string;
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const refreshCoordinator = inject(AuthRefreshCoordinator);
  const authService = inject(AuthService);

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

      if (isExcludedEndpoint || !shouldRefresh) {
        return throwError(() => error);
      }

      return refreshCoordinator.refreshOnce().pipe(

        switchMap(() => {
          // Retry the original request after token rotation.
          return next(req);
        }),

        catchError(refreshError => {

          if (
            refreshError instanceof HttpErrorResponse &&
            refreshError.status === 401
          ) {
            authService.clearCurrentUser();
          }

          return throwError(() => refreshError);
        })
      );
    })
  );
};