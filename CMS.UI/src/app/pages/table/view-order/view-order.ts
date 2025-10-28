import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { OrderInterface } from './models';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-view-order',
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  templateUrl: './view-order.html',
  styleUrl: './view-order.css'
})
export class ViewOrder implements OnInit {
  private dialogRef = inject(MatDialogRef<ViewOrder>);
  public data = inject(MAT_DIALOG_DATA);
  private http = inject(HttpClient);
  isLoading: boolean = true;
  orderDetail!: OrderInterface;

  ngOnInit(): void {
    this.getOrder();
  }

  getOrder(){
    this.isLoading = true;
    this.http.get<ApiResponse<OrderInterface>>(`${API_ENDPOINT_CONSTANTS.ORDER.ORDER_BY_TABLE}?tableId=${this.data.tableId}`).subscribe({
      next: (res) => {
        this.orderDetail = res.data;
        this.isLoading = false;
      },
      error: (err) => {}
    })
  }

  getTotalItems(): number {
    if (!this.orderDetail?.orderItems) return 0;
    return this.orderDetail.orderItems.reduce((total, item) => total + item.quantity, 0);
  }

  cancel = (): void => this.dialogRef.close(null);
}
