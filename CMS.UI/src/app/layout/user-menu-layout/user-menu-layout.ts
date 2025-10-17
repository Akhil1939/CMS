import { Component, inject, NgZone, OnInit } from '@angular/core';
import { LoaderService } from '../../shared/services/loader-service';
// import { RESTURANTCONST } from '../../shared/constants/resturant-detail-constant';
import { RouterLink, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';

@Component({
  selector: 'app-user-menu-layout',
  imports: [RouterOutlet, CommonModule, MatProgressBarModule, RouterLink],
  templateUrl: './user-menu-layout.html',
  styleUrl: './user-menu-layout.css'
})
export class UserMenuLayout implements OnInit {
  private loaderService = inject(LoaderService);
  private ngZone = inject(NgZone);
  private restaurantService = inject(RestaurantService);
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
    this.restaurantInfo = this.restaurantService.getConfig();
  }
}
