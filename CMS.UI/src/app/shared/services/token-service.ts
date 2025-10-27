import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { JwtHelperService } from '@auth0/angular-jwt';
import { CookieService } from 'ngx-cookie-service';
import { Observable, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class TokenService {
  private jwtHelper = new JwtHelperService();
  private cookieService = inject(CookieService);

  getTokens() {
    const accessToken = this.cookieService.get('AccessToken');
    const refreshToken = this.cookieService.get('RefreshToken');
    return { accessToken, refreshToken };
  }

  getCustomerToken() {
    const userToken = this.cookieService.get('CustomerToken');
    return userToken;
  }

  decodeToken(token: string): any {
    try {
      return this.jwtHelper.decodeToken(token);
    } catch {
      return null;
    }
  }

  isTokenExpired(token: string): boolean {
    try {
      return this.jwtHelper.isTokenExpired(token);
    } catch {
      return true;
    }
  }

  clearCookies = () => {
    this.cookieService.delete('AccessToken', '/');
    this.cookieService.delete('RefreshToken', '/');
  };

  removeCustomerCookie = () => {
    this.cookieService.delete('CustomerToken', '/');
  }

  validateToken(): Observable<{
    isValid: boolean;
    isExpired: boolean | null;
    isRememberMe: boolean;
  }> {
    const { accessToken, refreshToken } = this.getTokens();

    if (!accessToken) return of({ isValid: false, isExpired: null, isRememberMe: false });

    const isExpired = this.isTokenExpired(accessToken);
    const decodedAccess = this.decodeToken(accessToken);
    const decodedRefresh = this.decodeToken(refreshToken);

    const rememberMe = decodedRefresh?.RememberMe === 'True';

    if (!decodedAccess) return of({ isValid: false, isExpired: null, isRememberMe: rememberMe });

    return of({
      isValid: !isExpired,
      isExpired,
      isRememberMe: rememberMe
    });
  }
}
