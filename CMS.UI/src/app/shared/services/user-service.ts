import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { RefreshTokenResponse } from '../../core/guards/models/refresh-token-response.interface';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private userSubject = new BehaviorSubject<RefreshTokenResponse | null>(null);
  user$ = this.userSubject.asObservable();

  setUser(user: RefreshTokenResponse) {
    this.userSubject.next(user);
  }

  getUserValue(): RefreshTokenResponse | null {
    return this.userSubject.getValue();
  }

  clearUser() {
    this.userSubject.next(null);
  }

}
