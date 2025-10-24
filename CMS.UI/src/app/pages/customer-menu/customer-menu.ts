import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { CartItem, MenuInterface, MenuItemInterface, OrderInterface } from './models';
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
import { NgxStarsModule } from 'ngx-stars';
import { ViewMenu } from './view-menu/view-menu';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { RestaurantService } from '../../shared/services/restaurant-service';
import { ActivatedRoute } from '@angular/router';
import { MatBadgeModule } from '@angular/material/badge';
import { MatMenuModule } from '@angular/material/menu';

@Component({
  selector: 'app-customer-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule, NgxStarsModule, MatProgressBarModule, MatBadgeModule, MatMenuModule],
  templateUrl: './customer-menu.html',
  styleUrl: './customer-menu.css'
})
export class CustomerMenu implements OnInit {
  private http = inject(HttpClient);
  private toastrService = inject(ToastrService);
  private dailog = inject(MatDialog);
  private restaurantService = inject(RestaurantService);
  private route = inject(ActivatedRoute);
  menuData!: MenuInterface[];
  cart: CartItem[] = [];
  tableId!: number;
  restaurantId!: number;
  tableName!: string;
  orderId: number = 0;
  orderDetail!: OrderInterface;

  constructor() {
    this.route.queryParams.subscribe(params => {
      this.tableId = params['tableId'];
      this.tableName = params['tableName'];
      this.restaurantId = params['restaurantId'] || this.restaurantService.getConfig().RESTAURANT_ID
    });
  }

  ngOnInit(): void {
    this.getMenuData();
    this.getOrder();
  }

  private getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>(`/api/usermenu?restaurantId=${this.restaurantService.getConfig().RESTAURANT_ID}`).subscribe({
      next: (res) => this.menuData = [...res.data],
      error: (err) => this.toastrService.error('Error fetching data')
    });
  }

  private getOrder() {
    this.http.get<ApiResponse<OrderInterface>>(`/api/order/order-by-table?tableId=${this.tableId}`).subscribe({
      next: (res) => {
        console.log("Order response - ",res)
        this.orderDetail = res.data;
        this.orderId = res.data.orderId;
        this.cart = res.data.orderItems;
      },
      error: (err) => this.toastrService.error('Error fetching data')
    })
  }

  openRatingDailog = (menuItem: MenuItemInterface) =>
    openDailog(this.dailog, ViewMenu, '500px', { ...menuItem }).subscribe(result => result ? this.getMenuData() : null);

  addToCart(menuItem: MenuItemInterface) {
    const existingItem = this.cart.find(item => item.menuItemId === menuItem.menuItemId);
    if (existingItem) {
      existingItem.quantity += 1;
    }
    else {
      this.cart.push({
        menuItemId: menuItem.menuItemId,
        menuItemName: menuItem.menuName,
        price: menuItem.price,
        quantity: 1,
        notes: ''
      });
    }
    this.toastrService.success('Added to cart');
  }

  removeFromCart(menuItemId: number) {
    this.cart = this.cart.filter(item => item.menuItemId !== menuItemId);
  }

  updateQuantity(menuItemId: number, quantity: number) {
    if (quantity <= 0) {
      this.removeFromCart(menuItemId);
      return;
    }

    const item = this.cart.find(item => item.menuItemId === menuItemId);
    if (item) {
      item.quantity = quantity;
    }
  }

  getTotalItems(): number {
    return this.cart.reduce((total, item) => total + item.quantity, 0);
  }

  getTotalPrice(): number {
    return this.cart.reduce((total, item) => total + (item.price * item.quantity), 0);
  }

  placeOrder() {
    if (!this.tableId) {
      this.toastrService.error('Table information missing');
      return;
    }

    const order = {
      orderId: this.orderId,
      tableId: this.tableId,
      orderItems: this.cart,
      totalAmount: this.getTotalPrice()
    };

    console.log("Order details - ", order);

    this.http.post<ApiResponse<any>>('/api/order', order).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.getOrder();
      },
      error: (err) => {
        this.toastrService.error(err.error?.message || 'Something went wrong');
      }
    });
  }

}
