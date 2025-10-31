import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { CustomerLoginFormControl, CustomerLoginFormInterface, CustomerLoginFormLabel, CustomerOTPFormControl, CustomerOTPFormInterface, CustomerOTPFormLabel } from './models';
import { PhoneNumberValidator } from '../../../shared/validators/phone-number.validator';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-customer-auth',
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './customer-auth.html',
  styleUrl: './customer-auth.css'
})
export class CustomerAuth implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<CustomerAuth>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  customerLoginForm!: FormGroup;
  customerOTPForm!: FormGroup;
  customerFormLabel = CustomerLoginFormLabel;
  customerFormControl = CustomerLoginFormControl;
  customerOrderId: number = 0;
  customerOtpFormControl = CustomerOTPFormControl;
  customerOtpFormLabel = CustomerOTPFormLabel;
  isSubmitting = false;

  ngOnInit(): void {
    this.initializeCustomerLoginForm();
  }

  private initializeCustomerLoginForm() {
    this.customerLoginForm = this.fb.group<CustomerLoginFormInterface>({
      customerName: this.fb.control('', [Validators.required, Validators.maxLength(70)]),
      customerEmail: this.fb.control('', [Validators.required, Validators.email, Validators.maxLength(100)]),
      customerPhoneNo: this.fb.control('', [Validators.required, PhoneNumberValidator])
    })
  }

  private initializeCustomerOTPForm() {
    this.customerOTPForm = this.fb.group<CustomerOTPFormInterface>({
      customerOrderId: this.fb.control(this.customerOrderId, Validators.required),
      oTP: this.fb.control('', Validators.required)
    })
  }

  submit(): void{
    if(this.customerLoginForm.invalid) {
      this.customerLoginForm.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.CUSTOMER_ORDER.POST, this.customerLoginForm.value).subscribe({
      next: (res) => {
        if(res.success){
          this.isSubmitting = false;
          this.toastrService.success(res.message);
          this.customerOrderId = res.data.customerOrderId;
          this.initializeCustomerOTPForm();
        }
      },
      error: (err) => this.toastrService.error(err.error?.message || 'Something went wrong')
    })
  }

  verifyOTP(): void{
    if(this.customerOTPForm.invalid){
      this.customerLoginForm.markAllAsTouched();
      return;
    }
    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.CUSTOMER_ORDER.CHECK_OTP, this.customerOTPForm.value).subscribe({
      next: (res) => {
        if(res.success){
          this.toastrService.success(res.message);
          this.dialogRef.close(true);
        }
      },
      error: (err) => this.toastrService.error(err.error.error || 'Something went wrong')
    })
  }

  cancel = (): void => this.dialogRef.close(null);
}
