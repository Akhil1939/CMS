import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { BOOKING_FORM_CONTROL, BOOKING_FORM_LABEL, BookingFormInterface } from './models';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { PhoneNumberValidator } from '../../../shared/validators/phone-number.validator';

@Component({
  selector: 'app-book-table',
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatProgressSpinnerModule],
  templateUrl: './book-table.html',
  styleUrl: './book-table.css'
})
export class BookTable implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<BookTable>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  bookingForm!: FormGroup;
  bookingFormControl = BOOKING_FORM_CONTROL;
  bookingLabel = BOOKING_FORM_LABEL;
  isSubmitting = false;

  ngOnInit(): void {
    this.initializeBookingForm();
    console.log("Data received in dialog: ", this.data);
  }

  private initializeBookingForm() {
    this.bookingForm = this.fb.group<BookingFormInterface>({
      restaurantId: this.fb.control(this.data.restaurantId, Validators.required),
      customerName: this.fb.control('', Validators.required),
      customerEmail: this.fb.control('', [Validators.email]),
      customerPhoneNo: this.fb.control('', [Validators.required, PhoneNumberValidator]),
      tableId: this.fb.control(this.data.tableId, Validators.required),
    });
  }

  submit() {
    if(this.bookingForm.invalid) return;

    this.isSubmitting = true;
    this.http.post<ApiResponse<any>>('/api/usertable', this.bookingForm.value).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        res.success ? this.toastrService.success(res.message) : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.toastrService.error(err.error?.message || 'Something went wrong')
      }
    })
  }

  cancel = (): void => this.dialogRef.close(null);
}
