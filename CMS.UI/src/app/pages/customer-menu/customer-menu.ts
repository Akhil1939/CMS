import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
// import { RESTURANTCONST } from '../../shared/constants/resturant-detail-constant';
import { MenuInterface, MenuItemInterface } from './models';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { FormsModule } from '@angular/forms';
import { openDailog } from '../../shared/utils/dailog-helper';
import { MatDialog } from '@angular/material/dialog';
import { AddRating } from './add-rating/add-rating';
import { NgxStarsModule } from 'ngx-stars';
import { ViewMenu } from './view-menu/view-menu';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';

@Component({
  selector: 'app-customer-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule, NgxStarsModule, MatProgressBarModule],
  templateUrl: './customer-menu.html',
  styleUrl: './customer-menu.css'
})
export class CustomerMenu implements OnInit {
  private http = inject(HttpClient);
  private toastrService = inject(ToastrService);
  private dailog = inject(MatDialog);
  private restaurantService = inject(RestaurantService);
  restaurantInfo!: RestaurantConfigInterface;
  menuData!: MenuInterface[];

  ngOnInit(): void {
    this.getMenuData();
  }

  private getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>(`/api/usermenu?restaurantId=${this.restaurantInfo.RESTAURANT_ID}`).subscribe({
      next: (res) => this.menuData = [...res.data],
      error: (err) => this.toastrService.error('Error fetching data')
    });
  }

  // openRatingDailog = (menuItemId: number) =>
  //   openDailog(this.dailog, AddRating, '500px', { menuItemId}).subscribe(result => result ? this.getMenuData() : null);

  openRatingDailog = (menuItem: MenuItemInterface) =>
    openDailog(this.dailog, ViewMenu, '500px', { ...menuItem }).subscribe(result => result ? this.getMenuData() : null);
}
