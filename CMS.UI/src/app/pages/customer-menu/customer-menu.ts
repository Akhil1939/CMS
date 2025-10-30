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
import { TokenService } from '../../shared/services/token-service';
import { CustomerAuth } from './customer-auth/customer-auth';
import { ViewBill } from './view-bill/view-bill';
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';
import { CookieService } from 'ngx-cookie-service';

@Component({
  selector: 'app-customer-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule, NgxStarsModule, MatProgressBarModule, MatBadgeModule, MatMenuModule, MatTooltipModule],
  templateUrl: './customer-menu.html',
  styleUrl: './customer-menu.css'
})
export class CustomerMenu implements OnInit {
  private http = inject(HttpClient);
  private toastrService = inject(ToastrService);
  private dailog = inject(MatDialog);
  private restaurantService = inject(RestaurantService);
  private route = inject(ActivatedRoute);
  private tokenService = inject(TokenService);
  private cookieService = inject(CookieService);
  originalCart: CartItem[] = [];
  menuData!: MenuInterface[];
  cart: CartItem[] = [];
  tableId!: number;
  restaurantId!: number;
  tableName!: string;
  orderId: number = 0;
  orderDetail!: OrderInterface;
  deleteOrderItemIds: number[] = [];
  customerToken: string | null = '';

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
    this.customerToken = this.tokenService.getCustomerToken();
  }

  private getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>(`${API_ENDPOINT_CONSTANTS.USERMENU.GET}?restaurantId=${this.restaurantService.getConfig().RESTAURANT_ID}`).subscribe({
      next: (res) => this.menuData = [...res.data],
      error: (err) => this.toastrService.error('Error fetching data')
    });
  }

  private getOrder() {
    if(!this.tableId || !this.tableName) {
      return;
    }
    this.http.get<ApiResponse<OrderInterface>>(`${API_ENDPOINT_CONSTANTS.ORDER.ORDER_BY_TABLE}?tableId=${this.tableId}`).subscribe({
      next: (res) => {
        this.orderDetail = res.data;
        this.orderId = res.data?.orderId ?? 0;
        this.cart = res.data?.orderItems ?? [];
        this.originalCart = (res.data?.orderItems ?? []).map(item => ({ ...item }));
        if(this.orderId == 0){
          this.tokenService.removeCustomerCookie();
          this.customerToken = '';
        }
      },
      error: (err) => this.toastrService.error(err.error?.message || 'Error fetching order data')
    })
  }

  openRatingDailog = (menuItem: MenuItemInterface) => openDailog(this.dailog, ViewMenu, '500px', { ...menuItem }).subscribe(result => result ? this.getMenuData() : null);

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
    const cartItem = this.cart.find(item => item.menuItemId === menuItemId);
    if(cartItem && cartItem.orderItemId)
    {
      this.deleteOrderItemIds.push(cartItem.orderItemId);
    }
    if(cartItem?.orderItemId) {
      this.toastrService.warning('Cannot delete this items');
      return;
    }
    this.cart = this.cart.filter(item => item.menuItemId !== menuItemId);
  }

  updateQuantity(menuItemId: number, quantity: number) {
    if (quantity <= 0) {
      this.removeFromCart(menuItemId);
      return;
    }
    const item = this.cart.find(item => item.menuItemId === menuItemId);
    if (item) {
      if(item.orderItemId) {
        const cartItem = this.originalCart.find(x => x.orderItemId == item.orderItemId);
        if(cartItem && cartItem.quantity > quantity) {
          this.toastrService.warning('Cannot make changes in this items');
          return;
        }
      }
      item.quantity = quantity;
    }
  }

  getTotalItems = (): number => this.cart.reduce((total, item) => total + item.quantity, 0);

  getTotalPrice = (): number => this.cart.reduce((total, item) => total + (item.price * item.quantity), 0);

  isCartUnchanged = (): boolean => JSON.stringify(this.cart) === JSON.stringify(this.originalCart);

  openViewBillDailog = () => openDailog(this.dailog, ViewBill, '500px', {orderId: this.orderId}).subscribe(result => result ? this.getOrder() : null);

  private checkUserIsRegister() {
    openDailog(this.dailog, CustomerAuth, '500px', {}).subscribe(result => {
      if(result) {
        this.customerToken = this.tokenService.getCustomerToken();
        this.placeOrder();
      }
    });
  }

  orderPlaceClicked() {
    if (!this.tableId) {
      this.toastrService.error('Table information missing');
      return;
    }
    else if((!this.customerToken || this.customerToken == '') && this.orderId == 0){
      this.checkUserIsRegister();
    }
    else if(!this.customerToken || this.customerToken == '') {
      this.toastrService.error('Cannot place order');
      return;
    }
    else {
      this.placeOrder();
    }
  }

  private placeOrder() {
    const order = {
      orderId: this.orderId,
      tableId: this.tableId,
      orderItems: this.cart,
      deleteOrderItemIds: this.orderId != 0 ? this.deleteOrderItemIds : [],
      totalAmount: this.getTotalPrice()
    };

    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.ORDER.POST, order, {withCredentials: true}).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.getOrder();
      },
      error: (err) => {
        this.toastrService.error(err.error.error || 'Something went wrong');
      }
    });
  }

}
