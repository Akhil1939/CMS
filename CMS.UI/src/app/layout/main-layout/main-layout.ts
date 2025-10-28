import { HttpClient } from '@angular/common/http';
import { Component, inject, NgZone, OnInit } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LoaderService } from '../../shared/services/loader-service';
import { CommonModule } from '@angular/common';
import {MatProgressBarModule} from '@angular/material/progress-bar';
import { LogoutService } from '../../shared/services/logout-service';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';
import { MatDialog } from '@angular/material/dialog';
import { openDailog } from '../../shared/utils/dailog-helper';
import { MyProfile } from './my-profile/my-profile';
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';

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
  private resturantService = inject(RestaurantService);
  private dailog = inject(MatDialog);
  restaurantInfo!: RestaurantConfigInterface;
  loading = false;

  ngOnInit(): void {
    this.loaderService.loading$.subscribe(status => {
      this.ngZone.run(() => {
        setTimeout(() => {
          this.loading = status;
        });
      });
    });

    this.restaurantInfo = this.resturantService.getConfig();
  }

  logout() {
    this.http.get(API_ENDPOINT_CONSTANTS.AUTHENTICATION.LOGOUT).subscribe({
      next: () => this.logoutService.logout()
    })
  }

  openMyProfileDailog = () => {
    openDailog(this.dailog, MyProfile, '500px', {}).subscribe();
  }
}
