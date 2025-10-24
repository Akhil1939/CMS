import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { RestaurantService } from '../../../shared/services/restaurant-service';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { RESTAURANT_FORM_CONTROL, RESTAURANT_LABEL, ResturantFormInterface } from './models';

@Component({
  selector: 'app-my-profile',
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatInputModule, MatFormFieldModule],
  templateUrl: './my-profile.html',
  styleUrl: './my-profile.css'
})
export class MyProfile implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<MyProfile>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  private restaurantService = inject(RestaurantService);
  restaurantForm!: FormGroup;
  restaurantFormControl = RESTAURANT_FORM_CONTROL;
  restaurantFormLabel = RESTAURANT_LABEL;
  validationError: string = '';
  isTimeValid: boolean = true;

  ngOnInit(): void {
    this.intializeRestaurantForm();
  }

  intializeRestaurantForm() {
    this.restaurantForm = this.fb.group<ResturantFormInterface>({
      RESTAURANT_NAME: this.fb.control(this.restaurantService.getConfig().RESTAURANT_NAME ?? '', Validators.required),
      RESTAURANT_START_TIME: this.fb.control(this.restaurantService.getConfig().RESTAURANT_START_TIME ?? '', Validators.required),
      RESTAURANT_END_TIME: this.fb.control(this.restaurantService.getConfig().RESTAURANT_END_TIME ?? '', Validators.required),
      RESTURANT_DUFFER_TIME_MINUTES: this.fb.control(this.restaurantService.getConfig().RESTURANT_DUFFER_TIME_MINUTES ?? 0, Validators.required)
    });

    this.restaurantForm.valueChanges.subscribe(() => {
      this.validateTime();
    });
  }

  validateTime() {
    const startTime = this.restaurantForm.get(this.restaurantFormControl.RESTAURANT_START_TIME)?.value;
    const endTime = this.restaurantForm.get(this.restaurantFormControl.RESTAURANT_END_TIME)?.value;
    this.validationError = '';
    this.isTimeValid = false;

    if (!startTime || !endTime) {
      return;
    }

    else if (startTime >= endTime) {
      this.validationError = 'End time must be after start time';
      return;
    }

    else if (startTime == endTime) {
      this.validationError = 'Start time and end time cannot be the same';
      return;
    }

    else {
      this.isTimeValid = true;
      this.validationError = '';
    }
  }

  submit() {
    if(this.restaurantForm.invalid || !this.isTimeValid) {
      return;
    }

    console.log("Restuanrant Form Value: ", this.restaurantForm.value);
    this.restaurantService.updateConfig(this.restaurantForm.value);
    console.log("Updated Restaurant Config: ", this.restaurantService.getConfig());
    this.toastrService.success('Restaurant details updated successfully', 'Success');
  }

  cancel = (): void => this.dialogRef.close(null);
}
