import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { RESTURANTCONST } from '../../shared/constants/resturant-detail-constant';
import { MenuInterface } from './models';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-customer-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule],
  templateUrl: './customer-menu.html',
  styleUrl: './customer-menu.css'
})
export class CustomerMenu implements OnInit {
  private http = inject(HttpClient);
  private toastrService = inject(ToastrService);
  restaurantInfo = RESTURANTCONST;
  menuData!: MenuInterface[];

  ngOnInit(): void {
    this,this.getMenuData();
  }

  getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>(`/api/usermenu?restaurantId=${this.restaurantInfo.RESTURANT_ID}`).subscribe({
      next: (res) => this.menuData = res.data,
      error: (err) => this.toastrService.error('Error fetching data')
    });
  }
}
