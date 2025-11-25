import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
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
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';

@Component({
  selector: 'app-menu',
  imports: [CommonModule, MatButtonModule, MatIconModule, MatCardModule, MatTooltipModule, MatSlideToggleModule, FormsModule],
  templateUrl: './menu.html',
  styleUrl: './menu.css'
})
export class Menu implements OnInit {
  private http = inject(HttpClient);
  private dailog = inject(MatDialog);
  private confirmationService = inject(ConfirmationService);
  private toastrService = inject(ToastrService);
  menuData!: MenuInterface[];

  ngOnInit(): void {
    this.getMenuData();
  }

  getMenuData(){
    this.http.get<ApiResponse<MenuInterface[]>>(API_ENDPOINT_CONSTANTS.MENU.GET).subscribe({
      next: (res) => this.menuData = res.data,
      error: () => this.toastrService.error('Error fetching data')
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
        this.http.delete<ApiResponse<any>>(`${API_ENDPOINT_CONSTANTS.MENU.DELETE}?menuId=${menuId}`).subscribe({
          next: (res) => {
            res.success ? this.toastrService.success(res.message) : null;
            this.getMenuData();
          },
          error: (err) =>  this.toastrService.error(err.error.error || 'Something went wrong')
        });
      }
    });
  }

  deleteMenuItem(menuItemId: number) {
    this.confirmationService.confirm(DELETEMENUITEMCONFIG).then(confirmed => {
      if(confirmed)
      {
        this.http.delete<ApiResponse<any>>(`${API_ENDPOINT_CONSTANTS.MENU.DELETE_MENU_ITEM}?menuitemid=${menuItemId}`).subscribe({
          next: (res) => {
            res.success ? this.toastrService.success(res.message) : null;
            this.getMenuData();
          },
          error: (err) =>  this.toastrService.error(err.error.error || 'Something went wrong')
        });
      }
    });
  }

  toggleMenuActive(menuId: number) {
    this.http.patch<ApiResponse<any>>(`${API_ENDPOINT_CONSTANTS.MENU.IS_ACTIVE}?menuId=${menuId}`, null).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message) : null;
        this.getMenuData();
      },
      error: (err) =>  this.toastrService.error(err.error.error || 'Something went wrong')
    });
  }

  exportMenuItemsToExcel() {
    this.http.get(`${API_ENDPOINT_CONSTANTS.MENU.EXPORT_MENU_ITEMS}`, { responseType: 'blob' }).subscribe(blob => {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = 'MenuItems.xlsx';
      a.click();
      URL.revokeObjectURL(url);
    });
  }

  exportMenuItemsToPDF() {
    this.http.get(`${API_ENDPOINT_CONSTANTS.MENU.EXPORT_MENU_ITEMS_PDF}`, { responseType: 'blob' }).subscribe(blob => {
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = 'MenuItems.pdf';
      a.click();
      URL.revokeObjectURL(url);
    });
  }
}
