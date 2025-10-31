import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableResponseInterface } from './models';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { openDailog } from '../../shared/utils/dailog-helper';
import { MatDialog } from '@angular/material/dialog';
import { BookTable } from './book-table/book-table';
import { RestaurantConfigInterface } from '../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../shared/services/restaurant-service';
import { API_ENDPOINT_CONSTANTS } from '../../shared/constants';

@Component({
  selector: 'app-customer-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './customer-table.html',
  styleUrls: ['./customer-table.css']
})
export class CustomerTable implements OnInit {
  private http = inject(HttpClient);
  private dailog = inject(MatDialog);
  private restaurantService = inject(RestaurantService);
  tableData: TableResponseInterface[] = [];
  restaurantInfo!: RestaurantConfigInterface;

  ngOnInit(): void {
    this.getTableData();
  }

  private getTableData() {
    this.restaurantInfo = this.restaurantService.getConfig();
    this.http.get<ApiResponse<{ tables: TableResponseInterface[]; count: number }>>(`${API_ENDPOINT_CONSTANTS.USER_TABLE.GET}?restaurantId=${this.restaurantInfo.RESTAURANT_ID}`).subscribe({
      next: (res) => {
        this.tableData = res.data.tables || [];
      },
      error: (err) => console.error('Error fetching tables:', err)
    });
  }

  tableClick = (tableId: number, tableName: string, restaurantId: number, imgUrl: string) =>
    openDailog(this.dailog, BookTable, '600px', { tableId: tableId, tableName: tableName, restaurantId: restaurantId, imgUrl: imgUrl }).subscribe(result => result ? this.getTableData() : null);
}
