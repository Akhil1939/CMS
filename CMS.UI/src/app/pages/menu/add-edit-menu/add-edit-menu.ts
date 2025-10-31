import { Component, Inject, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { AddEditMenuFormInterface, MENU_FORM_CONTROL, MENU_LABLE } from '../models';
import { CommonModule } from '@angular/common';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { ToastrService } from 'ngx-toastr';
import {MatProgressSpinnerModule} from '@angular/material/progress-spinner';
import { RestaurantConfigInterface } from '../../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../../shared/services/restaurant-service';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-add-edit-menu',
  imports: [CommonModule, ReactiveFormsModule, MatInputModule, MatFormFieldModule, MatDialogModule, MatButtonModule, MatProgressSpinnerModule],
  templateUrl: './add-edit-menu.html',
  styleUrl: './add-edit-menu.css'
})
export class AddEditMenu implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AddEditMenu>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  private restaurantService = inject(RestaurantService);
  menuForm!: FormGroup;
  menuFormControl = MENU_FORM_CONTROL;
  menuLabel = MENU_LABLE;
  isSubmitting = false;
  resturantInfo!: RestaurantConfigInterface;

  ngOnInit(): void {
    this.initializeMenuForm();
  }

  private initializeMenuForm() {
    this.resturantInfo = this.restaurantService.getConfig();
    this.menuForm = this.fb.group<AddEditMenuFormInterface>({
      menuId: this.fb.control(this.data?.menuId ?? 0, this.data?.menuId ? Validators.required : null),
      restaurantId: this.fb.control(this.data?.resturantId ?? this.resturantInfo.RESTAURANT_ID, Validators.required),
      menuName: this.fb.control(this.data?.menuName ?? '', [Validators.required, Validators.maxLength(50)]),
      description: this.fb.control(this.data?.description ?? '')
    });
  }

  submit() {
    if (this.menuForm.invalid){
      this.menuForm.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    const request$ = this.data?.menuId ? this.EditMenu() : this.AddMenu();
    request$.subscribe({
      next: (res) => {
        this.isSubmitting = false;
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.toastrService.error(err.error.error || 'Something went wrong');
      }
    })
  }

  private AddMenu = () => this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.MENU.POST, this.menuForm.value);

  private EditMenu = () => this.http.patch<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.MENU.PATCH, this.menuForm.value);

  cancel = (): void => this.dialogRef.close(null);
}
