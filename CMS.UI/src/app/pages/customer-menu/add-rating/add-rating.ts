import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { RATING_FORM_CONTROL, RATING_LABEL, ratingFormInterface } from './models';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { NgxStarsModule } from 'ngx-stars';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { API_ENDPOINT_CONSTANTS } from '../../../shared/constants';

@Component({
  selector: 'app-add-rating',
  imports: [CommonModule, ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatDialogModule, NgxStarsModule, MatProgressSpinnerModule],
  templateUrl: './add-rating.html',
  styleUrl: './add-rating.css'
})
export class AddRating implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AddRating>);
  private http = inject(HttpClient);
  public data = inject(MAT_DIALOG_DATA);
  private toastrService = inject(ToastrService);
  ratingForm!: FormGroup;
  ratingFormControl = RATING_FORM_CONTROL;
  ratingLabel = RATING_LABEL;
  isSubmitting = false;

  ngOnInit(): void {
    this.initializeRatingForm();
  }

  private initializeRatingForm() {
    this.ratingForm = this.fb.group<ratingFormInterface>({
      menuItemId: this.fb.control(this.data.menuItemId, Validators.required),
      score: this.fb.control(0, [Validators.required, Validators.min(1), Validators.max(5)]),
      comment: this.fb.control('', Validators.maxLength(200)),
      customerName: this.fb.control('', Validators.maxLength(70)),
      customerEmail: this.fb.control('', [Validators.email, Validators.maxLength(100)])
    });
  }

  submit() {
    if(this.ratingForm.invalid) {
      this.ratingForm.markAllAsTouched();
      return;
    }
    this.isSubmitting = true;
    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.RATING.POST, this.ratingForm.value).subscribe({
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

  cancel = (): void => this.dialogRef.close(null);
}
