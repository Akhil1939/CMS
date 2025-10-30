import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { TABLE_COLUMN, TableResponseInterface } from './models';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { GenericTable } from '../../shared/components/generic-table/generic-table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { Sort } from '@angular/material/sort';
import { openDailog } from '../../shared/utils/dailog-helper';
import { MatDialog } from '@angular/material/dialog';
import { AddEditTable } from './add-edit-table/add-edit-table';
import { FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';
import { QRCodeComponent } from 'angularx-qrcode';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ViewOrder } from './view-order/view-order';
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';
import { ConfirmationService } from '../../shared/services/confirmation-service';
import { DELETETABLECONFIG } from './constants';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-table',
  imports: [CommonModule, GenericTable, MatIconModule, MatButtonModule, FormsModule, MatInputModule, MatIconModule, MatFormFieldModule, ReactiveFormsModule, QRCodeComponent, MatTooltipModule],
  templateUrl: './table.html',
  styleUrl: './table.css'
})
export class Table implements OnInit {
  private http = inject(HttpClient);
  private dailog = inject(MatDialog);
  private restaurantService = inject(RestaurantService);
  private confirmationService = inject(ConfirmationService);
  private toastrService = inject(ToastrService);
  searchControl = new FormControl('');
  tableData!: TableResponseInterface[];
  totalRecords!: number;
  tableColumn = TABLE_COLUMN;
  pageNumber = 1;
  pageSize = 5;
  tableName = '';
  sort = 'default';
  sortDirection = 'asc';
  restaurantInfo!: RestaurantConfigInterface;

  ngOnInit(): void {
    this.getData();
    this.setSearchControl();
  }

  private setSearchControl() {
    this.searchControl.valueChanges
      .pipe( debounceTime(300), distinctUntilChanged() )
      .subscribe((value: string | null) => { this.onSearch(value ?? ''); });
  }

  private getData() {
    this.restaurantInfo = this.restaurantService.getConfig();
    let params = new HttpParams()
      .set('restaurantId', this.restaurantInfo.RESTAURANT_ID)
      .set('PageNumber', this.pageNumber)
      .set('PageSize', this.pageSize)
      .set('OrderBy', this.sort)
      .set('SortDirection', this.sortDirection);

      if (this.tableName.trim() !== '') {
        params = params.set('tableName', this.tableName);
      }

    this.http.get<ApiResponse<{ tables: TableResponseInterface[]; count: number }>>(API_ENDPOINT_CONSTANTS.TABLE.GET, {params}).subscribe({
      next: (res) => {
        this.tableData = res.data.tables;
        this.totalRecords = res.data.count;
      }
    });
  }

  onPageChange(event: any) {
    this.pageNumber = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.getData();
  }

  onSortChange(sort: Sort) {
    this.sort = sort.direction ? sort.active : 'default';
    this.sortDirection = sort.direction || 'asc';
    this.getData();
  }

  onSearch(value: string){
    this.tableName = value;
    this.pageNumber = 1;
    this.getData();
  }

  openAddEditTableDailog = (table?: TableResponseInterface) =>
    openDailog(this.dailog, AddEditTable, '500px', table ? {...table} : {}).subscribe(result => result ? this.getData() : null);

  generateTableQRCode(table: TableResponseInterface): string {
    const baseUrl = window.location.origin;
    return `${baseUrl}/user-menu?tableId=${table.tableId}&tableName=${encodeURIComponent(table.tableName)}&restaurantId=${this.restaurantInfo.RESTAURANT_ID}`;
  }

  downloadQRCode(table: TableResponseInterface) {
    setTimeout(() => {
      const qrElement = document.querySelector(`qrcode[qrid="table-${table.tableId}"]`);
      if (qrElement) {
        const img = qrElement.querySelector('img') as HTMLImageElement;
        if(img){
          const link = document.createElement('a');
          link.download = `QR_Table_${table.tableName}.png`;
          link.href = img.src;
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
        }
      }
    }, 100);
  }

  deleteTable(tableId: number) {
    this.confirmationService.confirm(DELETETABLECONFIG).then(confirmed => {
      if(confirmed) {
        this.http.delete<ApiResponse<any>>(`${API_ENDPOINT_CONSTANTS.TABLE.DELETE}?tableId=${tableId}`).subscribe({
          next: (res) => {
            res.success ? this.toastrService.success(res.message) : null;
            this.getData();
          },
          error: (err) =>  this.toastrService.error(err.error.error || 'Something went wrong')
        })
      }
    })
  }

  openViewOrderDailog = (tableId: number) => openDailog(this.dailog, ViewOrder, '500px', { tableId: tableId}).subscribe();
}
