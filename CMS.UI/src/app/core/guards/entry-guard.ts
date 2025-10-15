import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { RefreshTokenResponse } from './models/refresh-token-response.interface';
import { TokenService } from '../../shared/services/token-service';

export const entryGuard: CanActivateFn = (route, state) => {
  const http = inject(HttpClient);
  const router = inject(Router);
  const tokenService = inject(TokenService);

  return tokenService.validateToken().pipe(
    switchMap(result => {
      if(result.isValid && !result.isExpired) {
        router.navigateByUrl('/dashboard');
        return of(false);
      }
      if(result.isExpired && result.isRememberMe) {
        return http.get<ApiResponse<RefreshTokenResponse>>('/api/authentication/refresh-token').pipe(
          map((res) => {
            router.navigateByUrl('/dashboard');
            return false;
          }),
          catchError(() => {
            tokenService.clearCookies();
            return of(true)
          })
        )
      }
      tokenService.clearCookies();
      return of(true);
      }),
      catchError(() => {
        tokenService.clearCookies();
        return of(true)
      })
    );

  // return http.get<ApiResponse<ValidateTokenResponse>>('/api/authentication/validate-token').pipe(
  //   switchMap((res) => {
  //     if(res.data.isValid && !res.data.isExpired) {
  //       router.navigateByUrl('/dashboard');
  //       return of(false);
  //     }
  //     if(res.data.isExpired && res.data.isRememberMe) {
  //       return http.get<ApiResponse<RefreshTokenResponse>>('/api/authentication/refresh-token').pipe(
  //         map((res) => {
  //           router.navigateByUrl('/dashboard');
  //           return false;
  //         }),
  //         catchError(() => of(true))
  //       )
  //     }
  //     return of(true);
  //   }),
  //   catchError(() => of(true))
  // )
};
