import { Component, Inject, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { AddEditMenuFormInterface, MENU_FORM_CONTROL, MENU_LABLE } from '../models';
import { CommonModule } from '@angular/common';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { RESTURANTCONST } from '../../../shared/constants/resturant-detail-constant';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-add-edit-menu',
  imports: [CommonModule, ReactiveFormsModule, MatInputModule, MatFormFieldModule, MatDialogModule, MatButtonModule],
  templateUrl: './add-edit-menu.html',
  styleUrl: './add-edit-menu.css'
})
export class AddEditMenu implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AddEditMenu>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  menuForm!: FormGroup;
  menuFormControl = MENU_FORM_CONTROL;
  menuLabel = MENU_LABLE;

  ngOnInit(): void {
    this.initializeMenuForm();
  }

  private initializeMenuForm() {
    console.log("data - ",this.data);
    this.menuForm = this.fb.group<AddEditMenuFormInterface>({
      menuId: this.fb.control(this.data?.menuId ?? 0, this.data?.menuId ? Validators.required : null),
      restaurantId: this.fb.control(this.data?.resturantId ?? RESTURANTCONST.RESTURANT_ID, Validators.required),
      menuName: this.fb.control(this.data?.menuName ?? '', Validators.required),
      description: this.fb.control(this.data?.description ?? '')
    });
    console.log("form value - ", this.menuForm);
  }

  submit() {
    if (this.menuForm.invalid) return;
    console.log(this.menuForm.value);
    this.data?.menuId ? this.EditMenu() : this.AddMenu();
  }

  private AddMenu() {
    this.http.post<ApiResponse<any>>('/api/menu', this.menuForm.value).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        debugger
        this.toastrService.error(err.error?.message || 'Something went wrong');
      }
    })
  }

  private EditMenu() {
    this.http.patch<ApiResponse<any>>('/api/menu', this.menuForm.value).subscribe({
      next: (res) => {
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.toastrService.error(err.error?.message || 'Something went wrong');
      }
    })
  }

  cancel = (): void => this.dialogRef.close(null);
}
