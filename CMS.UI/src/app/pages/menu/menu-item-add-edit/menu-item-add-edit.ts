import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { ADD_EDIT_MENU_ITEM_FORMCONTROL, ADD_EDIT_MENU_ITEM_LABEL, AddEditMenuItemFormInterface, MenuInterface } from '../models';
import { CommonModule } from '@angular/common';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { MatSelectModule } from '@angular/material/select'
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-menu-item-add-edit',
  imports: [CommonModule, ReactiveFormsModule, MatInputModule, MatFormFieldModule, MatDialogModule, MatButtonModule, MatSelectModule, MatSlideToggleModule, MatProgressSpinnerModule, MatProgressBarModule],
  templateUrl: './menu-item-add-edit.html',
  styleUrl: './menu-item-add-edit.css'
})
export class MenuItemAddEdit implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<MenuItemAddEdit>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  menuItemForm!: FormGroup;
  menuItemFormControl = ADD_EDIT_MENU_ITEM_FORMCONTROL;
  menuItemFormLabel = ADD_EDIT_MENU_ITEM_LABEL;
  menuList!: MenuInterface[];
  previewUrl: string | ArrayBuffer | null = null;
  selectedFile: File | null = null;
  isSubmitting = false;
  loading = false;

  ngOnInit(): void {
    this.getMenuList();
    this.intializeMenuItemForm();
  }

  private intializeMenuItemForm() {
    this.menuItemForm = this.fb.group<AddEditMenuItemFormInterface>({
      menuItemId: this.fb.control(this.data?.menuItemId ?? null, this.data?.menuItemId ? Validators.required : null),
      menuId: this.fb.control(this.data?.menuId ?? null, Validators.required),
      menuName: this.fb.control(this.data?.menuName ?? '', [Validators.required, Validators.maxLength(100)]),
      menuDesc: this.fb.control(this.data?.menuDesc ?? '', Validators.maxLength(200)),
      price: this.fb.control(this.data?.price ?? null, [Validators.required, Validators.min(1)]),
      menuImgLink: this.fb.control(this.data?.menuImgLink ?? null),
      imgUrl: this.fb.control(null),
      isActive: this.fb.control(this.data?.isActive ?? false)
    });
  }

  private getMenuList() {
    this.loading = true;
    this.http.get<ApiResponse<MenuInterface[]>>(API_ENDPOINT_CONSTANTS.MENU.MENU_LIST).subscribe({
      next: (res) => {
        this.menuList = res.data;
        this.loading = false;
      }
    });
  }

  cancel = (): void => this.dialogRef.close(null);

  onFileSelected(event: Event) {
    const fileInput = event.target as HTMLInputElement;
    if (fileInput.files && fileInput.files.length > 0) {
      const file = fileInput.files[0];

      const validImageTypes = ['image/jpeg', 'image/png', 'image/jpg', 'image/gif', 'image/webp'];
      if (!validImageTypes.includes(file.type)) {
        this.toastrService.error('Only image files (jpg, png, gif, webp) are allowed.');
        fileInput.value = ''; // clear input
        this.previewUrl = null;
        this.selectedFile = null;
        this.menuItemForm.patchValue({ imgUrl: null });
        return;
      }
      this.selectedFile = file;

      const reader = new FileReader();
      reader.onload = () => (this.previewUrl = reader.result);
      reader.readAsDataURL(this.selectedFile);

      this.menuItemForm.patchValue({
        imgUrl: this.selectedFile
      });
    }
  }

  submit() {
    if (this.menuItemForm.invalid) {
      this.menuItemForm.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    const request$ = this.data?.menuItemId ? this.editMenuItem() : this.addMenuItem();
    request$.subscribe({
      next: (res) => {
        this.isSubmitting = false;
        res.success ? this.toastrService.success(res.message, 'Success') : null;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSubmitting = false;
        console.log("Menu item err - ",err);
        this.toastrService.error(err.error.error || 'Something went wrong');
      }
    })
  }

  editMenuItem = () => this.http.patch<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.MENU.PATCH_MENU_ITEM, this.getFormData());

  addMenuItem = () => this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.MENU.POST_MENU_ITEM, this.getFormData());

  private getFormData(): FormData {
    const formData = new FormData();
    Object.entries(this.menuItemForm.value).forEach(([key, value]) => {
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
