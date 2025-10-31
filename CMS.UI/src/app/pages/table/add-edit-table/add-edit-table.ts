import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { TABLE_FORM_CONTROL, TABLE_LABEL, TableFormInterface } from './models';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { RestaurantConfigInterface } from '../../../shared/models/restaurant-config.interface';
import { RestaurantService } from '../../../shared/services/restaurant-service';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-add-edit-table',
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule, MatButtonModule, MatProgressSpinnerModule, MatInputModule, MatFormFieldModule, MatSlideToggleModule],
  templateUrl: './add-edit-table.html',
  styleUrl: './add-edit-table.css'
})
export class AddEditTable implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AddEditTable>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  private restaurantService = inject(RestaurantService);
  tableForm!: FormGroup;
  tableFormControl = TABLE_FORM_CONTROL;
  tableFormLabel = TABLE_LABEL;
  isEditMode = false;
  isSubmitting = false;
  previewUrl: string | ArrayBuffer | null = null;
  selectedFile: File | null = null;
  restaurantInfo!: RestaurantConfigInterface;

  ngOnInit(): void {
    this.intitializeTableForm();
    this.isEditMode = this.data?.tableId ? true : false;
  }

  private intitializeTableForm() {
    this.restaurantInfo = this.restaurantService.getConfig();
    this.tableForm = this.fb.group<TableFormInterface>({
      restaurantId: this.fb.control(this.data?.restaurantId ?? this.restaurantInfo.RESTAURANT_ID),
      tableId: this.fb.control(this.data?.tableId ?? 0),
      tableName: this.fb.control(this.data?.tableName ?? '', [Validators.required, Validators.maxLength(70)]),
      tableCapacity: this.fb.control(this.data?.tableCapacity ?? 0, [Validators.required, Validators.min(1)]),
      isAvailable: this.fb.control(this.data?.isAvailable ?? true),
      tableImageUrl: this.fb.control(this.data?.tableImageUrl ?? null),
      imgUrl: this.fb.control(null)
    })
  }

  onFileSelected(event: Event) {
    const fileInput = event.target as HTMLInputElement;
    if (fileInput.files && fileInput.files.length > 0) {
      const file = fileInput.files[0];

      const validImageTypes = ['image/jpeg', 'image/png', 'image/jpg', 'image/gif', 'image/webp'];
      if (!validImageTypes.includes(file.type)) {
        this.toastrService.error('Only image files (jpg, png, gif, webp) are allowed.');
        fileInput.value = '';
        this.previewUrl = null;
        this.selectedFile = null;
        this.tableForm.patchValue({ imgUrl: null });
        return;
      }
      this.selectedFile = file;

      const reader = new FileReader();
      reader.onload = () => (this.previewUrl = reader.result);
      reader.readAsDataURL(this.selectedFile);

      this.tableForm.patchValue({
        imgUrl: this.selectedFile
      });
    }
  }

  submit() {
    if (this.tableForm.invalid) {
      this.tableForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;

    const request$ = this.isEditMode ? this.editTable() : this.addTable();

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

  private addTable = () => this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.TABLE.POST, this.getFormData());

  private editTable = () => this.http.patch<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.TABLE.PATCH, this.getFormData());

  cancel = (): void => this.dialogRef.close(null);

  private getFormData(): FormData {
    const formData = new FormData();
    Object.entries(this.tableForm.value).forEach(([key, value]) => {
      if (value !== null && value !== undefined)
      {
        if (value instanceof File) {
          formData.append(key, value, value.name);
        }
        else {
          formData.append(key, value.toString());
        }
      }
    });
    return formData
  }
}
