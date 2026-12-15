import { inject, Service } from '@angular/core';
import { defer, finalize, Observable, shareReplay } from 'rxjs';
import { AuthService } from './auth-service';

@Service()
export class AuthRefreshCoordinator {

  private readonly authService = inject(AuthService);

  private refreshRequest$: Observable<unknown> | null = null;

  refreshOnce(): Observable<unknown> {

    console.log('Refresh coordinator triggered');

    if (!this.refreshRequest$) {

      console.log('Creating a new refresh request');

      this.refreshRequest$ = this.authService.refresh().pipe(

        finalize(() => {
          console.log('Refresh request completed. Resetting coordinator.');
          this.refreshRequest$ = null;
        }),

        shareReplay({
          bufferSize: 1,
          refCount: false
        })

      );
    }

    return this.refreshRequest$;
  }
}