import { HttpClient } from '@angular/common/http';
import { Component, inject, NgZone, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { RESTURANTCONST } from '../../shared/constants/resturant-detail-constant';
import { LoaderService } from '../../shared/services/loader-service';
import { CommonModule } from '@angular/common';
import {MatProgressBarModule} from '@angular/material/progress-bar';
import { LogoutService } from '../../shared/services/logout-service';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule, MatProgressBarModule],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css'
})
export class MainLayout implements OnInit {
  private http = inject(HttpClient);
  private router = inject(Router);
  private loaderService = inject(LoaderService);
  private ngZone = inject(NgZone);
  private logoutService = inject(LogoutService);
  restaurantInfo = RESTURANTCONST;
  loading = false;

  ngOnInit(): void {
    this.loaderService.loading$.subscribe(status => {
      this.ngZone.run(() => {
        setTimeout(() => {
          this.loading = status;
        });
      });
    });
  }

  logout() {
    this.http.get('/api/authentication/logout').subscribe({
      next: () => this.logoutService.logout()
    })
  }
}
