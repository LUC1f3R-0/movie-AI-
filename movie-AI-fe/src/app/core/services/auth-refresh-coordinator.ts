import { inject, Service } from '@angular/core';
import { defer, finalize, Observable, shareReplay } from 'rxjs';
import { AuthService } from './auth-service';

@Service()
export class AuthRefreshCoordinator {

  private readonly authService = inject(AuthService);
  private refreshRequest$: Observable<unknown> | null = null;

  refreshOnce(): Observable<unknown> {

    if (!this.refreshRequest$) {

      this.refreshRequest$ = defer(() => this.authService.refresh()).pipe(
        
        finalize(() => {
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