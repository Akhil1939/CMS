import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { ValidateTokenResponse } from './models/validate-token-response.interface';
import { RefreshTokenResponse } from './models/refresh-token-response.interface';
import { UserService } from '../../shared/services/user-service';

export const entryGuard: CanActivateFn = (route, state) => {
  const http = inject(HttpClient);
  const router = inject(Router);
  const userService = inject(UserService);

  return http.get<ApiResponse<ValidateTokenResponse>>('/api/authentication/validate-token').pipe(
    switchMap((res) => {
      if(res.data.isValid && !res.data.isExpired) {
        router.navigateByUrl('/dashboard');
        userService.setUser({
          rememberMe: false,
          resturantId: res.data.resturantId,
          resturantName: res.data.resturantName,
          resturantLogo: res.data.resturantLogo
        });
        console.log("validate-token response - ", res);
        return of(false);
      }
      if(res.data.isExpired && res.data.isRememberMe) {
        return http.get<ApiResponse<RefreshTokenResponse>>('/api/authentication/refresh-token').pipe(
          map((res) => {
            userService.setUser(res.data);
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
