import { HttpClient } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { RefreshTokenResponse } from './models/refresh-token-response.interface';
import { TokenService } from '../../shared/services/token-service';
import { API_ENDPOINT_CONSTANTS, ROUTE_CONSTANT } from '../../shared/constants';

export const entryGuard: CanActivateFn = (route, state) => {
  const http = inject(HttpClient);
  const router = inject(Router);
  const tokenService = inject(TokenService);
  const { accessToken, refreshToken } = tokenService.getTokens();
  debugger
  if(!accessToken || !refreshToken) {
    return of(true)
  }

  return tokenService.validateToken().pipe(
    switchMap(result => {
      if(result.isValid && !result.isExpired) {
        router.navigateByUrl(ROUTE_CONSTANT.DASHBOARD);
        return of(false);
      }
      if(result.isExpired && result.isRememberMe) {
        return http.get<ApiResponse<RefreshTokenResponse>>(API_ENDPOINT_CONSTANTS.AUTHENTICATION.REFRESHTOKEN).pipe(
          map((res) => {
            router.navigateByUrl(ROUTE_CONSTANT.DASHBOARD);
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
};
