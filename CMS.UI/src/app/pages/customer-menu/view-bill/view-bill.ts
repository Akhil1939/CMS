import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { BillInterface } from './models';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-view-bill',
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './view-bill.html',
  styleUrl: './view-bill.css'
})
export class ViewBill implements OnInit {
  private dialogRef = inject(MatDialogRef<ViewBill>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  billDetails!: BillInterface;
  isLoading: boolean = true;
  isSending: boolean = false;
  isSubmiting: boolean = false;

  ngOnInit(): void {
    this.getBillData();
  }

  private getBillData(): void {
    this.isLoading = true;
    this.http.get<ApiResponse<BillInterface>>(`${API_ENDPOINT_CONSTANTS.ORDER.ORDER_BY_ORDER_ID}?orderId=${this.data.orderId}`).subscribe({
      next: (res) => {
        this.billDetails = res.data;
        this.isLoading = false;
        console.log("Bill Details - ", this.billDetails);
      },
      error: (err) => this.toastrService.error(err.error?.message || 'Something went wrong')
    })
  }

  getTotalItems(): number {
    if (!this.billDetails?.orderItems) return 0;
    return this.billDetails.orderItems.reduce((total, item) => total + item.quantity, 0);
  }

  sendBillEmail() {
    this.isSending = true;
    this.http.get<ApiResponse<any>>(`${API_ENDPOINT_CONSTANTS.ORDER.GET_BILL_EMAIL}?orderId=${this.data.orderId}`).subscribe({
      next: (res) => {
        this.toastrService.success(res.message)
        this.isSending = false;
      },
      error: (err) => this.toastrService.error(err.error?.message || 'Something went wrong')
    })
  }

  getDiscountedPrice() {
    return (this.billDetails.totalAmount - (this.billDetails.totalAmount * (this.billDetails.discountPrecentage / 100)))
  }

  markAsPaid() {
    this.isSubmiting = true;
    debugger
    const params = new HttpParams()
    .set('orderId', this.data.orderId)
    .set('isDiscount', this.billDetails.isDiscount)
    .set('totalAmount', this.billDetails.isDiscount ? this.getDiscountedPrice() : this.billDetails.totalAmount);
    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.ORDER.MARK_AS_PAID, {}, { params }).subscribe({
      next: (res) => {
        this.toastrService.success(res.message);
        this.dialogRef.close(true);
        this.isSubmiting = false;
      },
      error: (err) => this.toastrService.error(err.error?.message || 'Something went wrong')
    })
  }

  cancel = (): void => this.dialogRef.close(null);
}
