import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { TimeFormatService } from '../../../../shared/services/time-format-service';
import { TimeSlot, TimeSlotDto } from './models';
import { ApiResponse } from '../../../../shared/models/api-response.interface';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { TimeFormatPipePipe } from '../../../../core/pipes/time-format-pipe';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { RestaurantConfigInterface } from '../../../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../../../shared/services/restaurant-service';

@Component({
  selector: 'app-available-slot',
  imports: [CommonModule, MatDialogModule, MatButtonModule, TimeFormatPipePipe, MatFormFieldModule, MatInputModule, ReactiveFormsModule, MatIconModule],
  templateUrl: './available-slot.html',
  styleUrl: './available-slot.css'
})
export class AvailableSlot implements OnInit {
  private dialogRef = inject(MatDialogRef<AvailableSlot>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  private timeFormatService = inject(TimeFormatService);
  private resturantService = inject(RestaurantService);
  private fb = inject(FormBuilder);
  bookedSlots: TimeSlot[] = [];
  timeForm!: FormGroup;
  validationError: string = '';
  isTimeValid: boolean = false;
  isToday: boolean = false;
  resturantInfo!: RestaurantConfigInterface;

  ngOnInit(): void {
    this.getSlots();
    this.initializeForm();
    this.resturantInfo = this.resturantService.getConfig();
  }

  private initializeForm() {
    this.timeForm = this.fb.group({
      startTime: [this.data?.startTime ?? '', [Validators.required]],
      endTime: [this.data?.endTime ?? '', [Validators.required]]
    });

    this.timeForm.valueChanges.subscribe(() => {
      this.validateTimeSlot();
    });

    const bookingDate = new Date(this.data.bookingDate);
    const now = new Date();
    this.isToday = bookingDate.getDate() === now.getDate() && bookingDate.getMonth() === now.getMonth() && bookingDate.getFullYear() === now.getFullYear();
  }

  private getSlots() {
    console.log("Data received in AvailableSlot dialog: ", this.data);
    const params = new HttpParams()
    .set('restaurantId', this.data.restaurantId.toString())
    .set('tableId', this.data.tableId.toString())
    .set('bookingDate', this.data.bookingDate);

    this.http.get<ApiResponse<TimeSlot[]>>('/api/usertable/available-slots', {params}).subscribe({
      next: (res) => {
        console.log('Available slots:', res);
        this.bookedSlots = res.data
      },
      error: (err) => {
        console.error('Error fetching available slots:', err);
        this.toastrService.error('Failed to load available slots. Please try again later.', 'Error');
      }
    })
  }

  validateTimeSlot(): void {
    const startTime = this.timeForm.get('startTime')?.value;
    const endTime = this.timeForm.get('endTime')?.value;
    this.validationError = '';
    this.isTimeValid = false;

    if (!startTime || !endTime) {
      return;
    }

    if (this.isToday) {
      const now = new Date();
      const currentTimeStr = `${now.getHours().toString().padStart(2, '0')}:${now.getMinutes().toString().padStart(2, '0')}`;

      if (startTime < currentTimeStr) {
        this.validationError = 'Start time cannot be earlier than current time';
        return;
      }
    }

    if (startTime >= endTime) {
      this.validationError = 'End time must be after start time';
      return;
    }

    if (startTime < this.resturantInfo.RESTAURANT_START_TIME || endTime > this.resturantInfo.RESTAURANT_END_TIME) {
      this.validationError = 'Booking must be between 10:00 AM and 10:00 PM';
      return;
    }

    const duration = +this.timeFormatService.transform(endTime, 'min') - +this.timeFormatService.transform(startTime, 'min');

    if (duration < 30) {
      this.validationError = 'Minimum booking duration is 30 minutes';
      return;
    }

    const hasConflict = this.checkTimeConflict(startTime, endTime);

    if (hasConflict) {
      this.validationError = `Time slot conflicts with existing booking. Please keep ${this.resturantInfo.RESTURANT_DUFFER_TIME_MINUTES}-minute buffer.`;
    }
    else {
      this.isTimeValid = true;
      this.validationError = '';
    }
  }

  private checkTimeConflict(startTime: string, endTime: string): boolean {
    if (this.bookedSlots.length === 0) return false;

    const requestedStart = +this.timeFormatService.transform(startTime, 'min');
    const requestedEnd = +this.timeFormatService.transform(endTime, 'min');

    for (const slot of this.bookedSlots) {
      const bookedStart = +this.timeFormatService.transform(slot.startTime, 'min');
      const bookedEnd = +this.timeFormatService.transform(slot.endTime, 'min');

      const bufferStart = bookedStart - this.resturantInfo.RESTURANT_DUFFER_TIME_MINUTES;
      const bufferEnd = bookedEnd + this.resturantInfo.RESTURANT_DUFFER_TIME_MINUTES;

      if (requestedStart < bufferEnd && requestedEnd > bufferStart) {
        return true;
      }
    }

    return false;
  }

  getSuggestedTimes(): { startTime: string; endTime: string; duration: number }[] {
    const suggestions: { startTime: string; endTime: string; duration: number }[] = [];

    if (this.bookedSlots.length === 0) {
      suggestions.push({ startTime: '10:00', endTime: '11:00', duration: 60 });
      suggestions.push({ startTime: '14:00', endTime: '15:00', duration: 60 });
      suggestions.push({ startTime: '19:00', endTime: '20:00', duration: 60 });
      return suggestions;
    }

    const busyPeriods: { start: number; end: number }[] = [];
    this.bookedSlots.forEach(slot => {
      const start = +this.timeFormatService.transform(slot.startTime, 'min') - this.resturantInfo.RESTURANT_DUFFER_TIME_MINUTES;
      const end = +this.timeFormatService.transform(slot.endTime, 'min') + this.resturantInfo.RESTURANT_DUFFER_TIME_MINUTES;
      busyPeriods.push({ start, end });
    });

    busyPeriods.sort((a, b) => a.start - b.start);
    const openTime = +this.timeFormatService.transform(this.resturantInfo.RESTAURANT_START_TIME, 'min');
    const closeTime = +this.timeFormatService.transform(this.resturantInfo.RESTAURANT_END_TIME, 'min');

    const now = new Date();
    const currentHours = now.getHours().toString().padStart(2, '0');
    const currentMinutes = now.getMinutes().toString().padStart(2, '0');

    let currentTime = this.isToday ? +this.timeFormatService.transform(`${currentHours}:${currentMinutes}`, 'min') : openTime;

    for (const busy of busyPeriods) {
      if (currentTime < busy.start) {
        const availableStart = currentTime;
        const availableEnd = Math.min(busy.start, availableStart + 60);

        if (availableEnd - availableStart >= 60) {
          suggestions.push({
            startTime: this.minutesToTime(availableStart),
            endTime: this.minutesToTime(availableEnd),
            duration: availableEnd - availableStart
          });
        }
      }
      currentTime = Math.max(currentTime, busy.end);
    }

    if (currentTime < closeTime - 60) {
      suggestions.push({
        startTime: this.minutesToTime(currentTime),
        endTime: this.minutesToTime(currentTime + 60),
        duration: 60
      });
    }

    return suggestions.slice(0, 3);
  }

  private minutesToTime(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return `${hours.toString().padStart(2, '0')}:${mins.toString().padStart(2, '0')}`;
  }

  useSuggestion(suggestion: { startTime: string; endTime: string }): void {
    this.timeForm.patchValue({
      startTime: suggestion.startTime,
      endTime: suggestion.endTime
    });
  }

  confirmSelection(): void {
    if (this.timeForm.invalid) {
      this.toastrService.error('Please enter both start and end time');
      return;
    }

    if (!this.isTimeValid) {
      this.toastrService.error('Please fix time slot conflicts before confirming');
      return;
    }

    const selectedTime = this.timeForm.value;
    this.dialogRef.close(selectedTime);
  }

  cancel = (): void => this.dialogRef.close(null);
}
