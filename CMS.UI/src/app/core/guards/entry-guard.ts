import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';

export const entryGuard: CanActivateFn = (route, state) => {
  const http = inject(HttpClient);
  const router = inject(Router);

  return http.get<any>('/api/authentication/validate-token').pipe(
    switchMap((res) => {
      if(res.data.isValid && !res.data.isExpired) {
        router.navigateByUrl('/dashboard');
        console.log("validate-token response - ", res);
        return of(false);
      }
      if(res.data.isExpired && res.data.isRememberMe) {
        return http.get<any>('/api/authentication/refresh-token').pipe(
          map(() => {
            router.navigateByUrl('/dashboard');
            return false;
          }),
          catchError(() => of(true))
        )
      }
      return of(true);
    }),
    catchError(() => of(true))
  )
};
