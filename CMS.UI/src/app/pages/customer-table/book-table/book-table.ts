import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { BOOKING_FORM_CONTROL, BOOKING_FORM_LABEL, BookingFormInterface } from './models';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { PhoneNumberValidator } from '../../../shared/validators/phone-number.validator';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule, provideNativeDateAdapter } from '@angular/material/core';
import { TimeFormatService } from '../../../shared/services/time-format-service';
import { openDailog } from '../../../shared/utils/dailog-helper';
import { AvailableSlot } from './available-slot/available-slot';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';
import { TimeFormatPipePipe } from '../../../core/pipes/time-format-pipe';

export interface TimeSlot {
  startTime: string;
  endTime: string;
  isAvailable: boolean;
}
export interface TimeSlotDialogData {
  bookingDate: string;
  availableSlots: TimeSlot[];
  restaurantId: number;
  tableId: number;
}

@Component({
  selector: 'app-book-table',
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatProgressSpinnerModule, MatDatepickerModule, MatNativeDateModule, TimeFormatPipePipe],
  templateUrl: './book-table.html',
  styleUrls: ['./book-table.css'],
  providers: [provideNativeDateAdapter()]
})
export class BookTable implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<BookTable>);
  private dailog = inject(MatDialog);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  private timeFormatService = inject(TimeFormatService)
  bookingForm!: FormGroup;
  bookingFormControl = BOOKING_FORM_CONTROL;
  bookingLabel = BOOKING_FORM_LABEL;
  isSubmitting = false;
  minDate!: Date;
  maxDate!: Date;

  ngOnInit(): void {
    this.initializeBookingForm();
  }

  private initializeBookingForm() {
    this.bookingForm = this.fb.group<BookingFormInterface>({
      restaurantId: this.fb.control(this.data.restaurantId, Validators.required),
      customerName: this.fb.control('', [Validators.required, Validators.maxLength(70)]),
      customerEmail: this.fb.control('', [Validators.email, Validators.required]),
      customerPhoneNo: this.fb.control('', [Validators.required, PhoneNumberValidator]),
      tableId: this.fb.control(this.data.tableId, Validators.required),
      startTime: this.fb.control('', Validators.required),
      endTime: this.fb.control('', Validators.required),
      bookingdate: this.fb.control('', Validators.required)
    });
    this.minDate = new Date();
    this.minDate.setHours(0, 0, 0, 0);
    this.maxDate = new Date();
    this.maxDate.setDate(this.maxDate.getDate() + 1);
    this.maxDate.setHours(23, 59, 59, 999);
  }

  submit() {
    if(this.bookingForm.invalid) {
      this.bookingForm.markAsTouched();
      return;
    }
    this.isSubmitting = true;
    const payload = {
      RestaurantId: this.bookingForm.value.restaurantId,
      CustomerName: this.bookingForm.value.customerName,
      CustomerEmail: this.bookingForm.value.customerEmail,
      CustomerPhoneNo: this.bookingForm.value.customerPhoneNo,
      TableId: this.bookingForm.value.tableId,
      StartTime: this.timeFormatService.transform(this.bookingForm.value.startTime, '24hr'),
      EndTime: this.timeFormatService.transform(this.bookingForm.value.endTime, '24hr'),
      Bookingdate: this.formatDateForBackend(this.bookingForm.value.bookingdate)
    };

    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.USER_TABLE.POST, payload).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        res.success ? this.toastrService.success(res.message) : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.toastrService.error(err.error.error || 'Something went wrong')
      }
    })
  }

  private formatDateForBackend(date: string): string {
    const d = new Date(date);
    const year = d.getFullYear();
    const month = (d.getMonth() + 1).toString().padStart(2, '0');
    const day = d.getDate().toString().padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  openAvailableSlotsDailog(): void {
    openDailog(this.dailog, AvailableSlot, '600px',
      {
        tableId: this.data.tableId,
        tableName: this.data.tableName,
        restaurantId: this.data.restaurantId,
        bookingDate: this.formatDateForBackend(this.bookingForm.value.bookingdate),
        startTime: this.bookingForm.value.startTime,
        endTime: this.bookingForm.value.endTime
      }).subscribe(slot => {
        if(slot)
        {
          this.bookingForm.patchValue({
            startTime: slot.startTime,
            endTime: slot.endTime
          });
        }
      });
  }

  cancel = (): void => this.dialogRef.close(null);
}
