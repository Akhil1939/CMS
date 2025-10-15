import { CommonModule } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { TableResponseInterface } from './models';
import { ApiResponse } from '../../shared/models/api-response.interface';
import { RESTURANTCONST } from '../../shared/constants/resturant-detail-constant';

@Component({
  selector: 'app-table',
  imports: [CommonModule],
  templateUrl: './table.html',
  styleUrl: './table.css'
})
export class Table implements OnInit {
  private http = inject(HttpClient);
  tableData!: TableResponseInterface[];
  totalRecords!: number;
  pageNumber = 1;
  pageSize = 5;
  tableName = 'v';

  ngOnInit(): void {
    this.getData();
  }

  private getData() {
    let params = new HttpParams()
      .set('restaurantId', RESTURANTCONST.RESTURANT_ID)
      .set('PageNumber', this.pageNumber)
      .set('PageSize', this.pageSize);

      if (this.tableName.trim() !== '') {
        params = params.set('tableName', this.tableName);
      }

    this.http.get<ApiResponse<{ tables: TableResponseInterface[]; count: number }>>(`/api/table`,{params}).subscribe({
      next: (res) => {
        console.log(res);
        this.tableData = res.data.tables;
        this.totalRecords = res.data.count;
      }
    });
  }
}
