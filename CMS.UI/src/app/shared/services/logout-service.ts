import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { ROUTE_CONSTANT } from '../constants';

@Injectable({
  providedIn: 'root'
})
export class LogoutService{
  private channel = new BroadcastChannel('auth_channel');
  private router = inject(Router);

  constructor() {
    this.channel.onmessage = (msg) => {
      if (msg.data === 'logout') {
        this.router.navigate([`/${ROUTE_CONSTANT.LOGIN}`]);
      }
    };
  }

  logout(broadcast = true) {
    if (broadcast) this.channel.postMessage('logout');
    this.router.navigate([`/${ROUTE_CONSTANT.LOGIN}`]);
  }
}
