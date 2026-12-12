import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';
import { authGueardGuard } from './auth-gueard-guard';

describe('authGueardGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) =>
    TestBed.runInInjectionContext(() => authGueardGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});
