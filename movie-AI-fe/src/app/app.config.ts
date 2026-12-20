import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { apiKeyInterceptor } from './interceptors/api-key-interceptor';
import { credentialsInterceptorInterceptor } from './interceptors/credentials-interceptor-interceptor';
import { authInterceptor } from './interceptors/auth-interceptor';

import { provideAppInitializer } from '@angular/core';
import { initializeAuth } from './initializers/auth-initializer';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),

    provideHttpClient(
      withInterceptors(
        [apiKeyInterceptor, credentialsInterceptorInterceptor, authInterceptor]
      )
    ),

    provideAppInitializer(initializeAuth)
  ]
};