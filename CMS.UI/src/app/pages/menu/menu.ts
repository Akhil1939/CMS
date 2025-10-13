import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { UserService } from '../../shared/services/user-service';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { MenuInterface, MenuItemInterface } from './models';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { openDailog } from '../../shared/utils/dailog-helper';
import { MatDialog } from '@angular/material/dialog';
import { AddEditMenu } from './add-edit-menu/add-edit-menu';
import { ConfirmationService } from '../../shared/services/confirmation-service';
import { DELETEMENUCONFIG, DELETEMENUITEMCONFIG } from './constants';
import { ToastrService } from 'ngx-toastr';
import { MenuItemAddEdit } from './menu-item-add-edit/menu-item-add-edit';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { FormsModule } from '@angular/forms';
import { QRCodeComponent } from 'angularx-qrcode';

@Component({
  selector: 'app-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule, QRCodeComponent],
  templateUrl: './menu.html',
  styleUrl: './menu.css'
})
export class Menu implements OnInit {
  private http = inject(HttpClient);
  private userService = inject(UserService);
  private dailog = inject(MatDialog);
  private confirmationService = inject(ConfirmationService);
  private toastrService = inject(ToastrService);
  restaurantName?: string;
  restaurantLogo?: string;
  restaurantId?: number;
  menuData!: MenuInterface[];
  url = "https://localhost:50611/user-menu";
  showQR = false;

  ngOnInit(): void {
    this.getMenuData();
    this.getResturantData();
  }

  getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>('/api/menu').subscribe({
      next: (res) => this.menuData = res.data,
      error: (err) => this.toastrService.error('Error fetching data')
    });
  }

  getResturantData(){
    this.userService.user$.subscribe(user => {
      if (user) {
        this.restaurantName = user.resturantName;
        this.restaurantLogo = user.resturantLogo;
        this.restaurantId = user.resturantId;
      }
    });
  }

  openAddEditMenuDailog = (menu?: MenuInterface) =>
    openDailog(this.dailog, AddEditMenu, '500px', menu ? {...menu} : {}).subscribe(result => result ? this.getMenuData() : null);

  openAddEditMenuItemDailog = (menuItem?: MenuItemInterface) =>
    openDailog(this.dailog, MenuItemAddEdit, '500px', menuItem ? {...menuItem} : {}).subscribe(result => result ? this.getMenuData() : null);

  deleteMenu(menuId: number) {
    this.confirmationService.confirm(DELETEMENUCONFIG).then(confirmed => {
      if(confirmed)
      {
        this.http.delete<ApiResponse<any>>(`/api/menu?menuId=${menuId}`).subscribe({
          next: (res) => {
            res.success ? this.toastrService.success(res.message) : null;
            this.getMenuData();
          },
          error: (err) =>  this.toastrService.error(err.error?.message || 'Something went wrong')
        });
      }
    });
  }

  deleteMenuItem(menuItemId: number) {
    this.confirmationService.confirm(DELETEMENUITEMCONFIG).then(confirmed => {
      if(confirmed)
      {
        this.http.delete<ApiResponse<any>>(`/api/menu/menuitem?menuitemid=${menuItemId}`).subscribe({
          next: (res) => {
            res.success ? this.toastrService.success(res.message) : null;
            this.getMenuData();
          },
          error: (err) =>  this.toastrService.error(err.error?.message || 'Something went wrong')
        });
      }
    });
  }

  toggleMenuActive(menuId: number) {
    this.http.patch<ApiResponse<any>>(`/api/menu/isActive?menuId=${menuId}`, null).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message) : null;
        this.getMenuData();
      },
      error: (err) =>  this.toastrService.error(err.error?.message || 'Something went wrong')
    });
  }

  generateQR() {
    this.showQR = !this.showQR;
  }

}
