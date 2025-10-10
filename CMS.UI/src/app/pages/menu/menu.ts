import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { UserService } from '../../shared/services/user-service';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { MenuInterface } from './models';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule],
  templateUrl: './menu.html',
  styleUrl: './menu.css'
})
export class Menu implements OnInit {
  private http = inject(HttpClient);
  private userService = inject(UserService);
  restaurantName?: string;
  restaurantLogo?: string;
  restaurantId?: number;
  menuData!: MenuInterface[];

  ngOnInit(): void {
    this.getMenuData();
    this.getResturantData();
    this.menuData = [];
  }

  getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>('/api/menu').subscribe({
      next: (res) => this.menuData = res.data,
      error: (err) => console.log("Menu Err - ",err)
    });
  }

  getResturantData(){
    this.userService.user$.subscribe(user => {
      if (user) {
        this.restaurantName = user.resturantName;
        this.restaurantLogo = user.resturantLogo;
        console.log("restaurantLogo - ", this.restaurantLogo);
        this.restaurantId = user.resturantId;
      }
    });
  }

}
