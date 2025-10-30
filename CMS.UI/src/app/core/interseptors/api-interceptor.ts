import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, finalize, throwError } from 'rxjs';
import { LoaderService } from '../../shared/services/loader-service';
import { ROUTE_CONSTANT } from '../../shared/constants';
import { TokenService } from '../../shared/services/token-service';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const loader = inject(LoaderService);
  const tokenService = inject(TokenService);
  const customerToken = tokenService.getCustomerToken();
  const { accessToken, refreshToken } = tokenService.getTokens();

  let headers = req.headers;
  if (customerToken) {
    headers = headers.set('CustomerToken', customerToken);
  }
  if(accessToken && refreshToken) {
    headers = headers.set('AccessToken', accessToken);
    headers = headers.set('RefreshToken', refreshToken);
  }
  const modifiedReq = req.clone({ headers, withCredentials: true });

  if (req.url.includes('refresh-token') || req.url.includes('validate-token')|| req.url.includes('menuList')) {
    return next(modifiedReq);
  }

  loader.show();
  return next(modifiedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if(error.status === 401){
        router.navigate([`/${ROUTE_CONSTANT.LOGIN}`]);
      }
      return throwError(() => error);
    }),
    finalize(() => loader.hide())
  );
};
