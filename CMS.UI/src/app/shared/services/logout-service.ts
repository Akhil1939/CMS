import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class LogoutService{
  private channel = new BroadcastChannel('auth_channel');
  private router = inject(Router);

  constructor() {
    this.channel.onmessage = (msg) => {
      if (msg.data === 'logout') {
        this.router.navigate(['/login']);
      }
    };
  }

  logout(broadcast = true) {
    if (broadcast) this.channel.postMessage('logout');
    this.router.navigate(['/login']);
  }
}
