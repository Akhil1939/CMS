import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { PhoneNumberValidator } from '../../../shared/validators/phone-number.validator';
import { PasswordStrengthValidator } from '../../../shared/validators/password-strength.validator';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { PasswordToggle } from '../../../shared/directives/password-toggle';
import { MatIconModule } from '@angular/material/icon';
import { Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { REGISTER_FORM_CONTROL, REGISTER_LABEL, RegistrationFormInterface } from './models';
import { ToastrService } from 'ngx-toastr';
import { API_ENDPOINT_CONSTANTS, ROUTE_CONSTANT } from '../../../shared/constants';

@Component({
  selector: 'app-register',
  imports: [CommonModule, ReactiveFormsModule, MatInputModule, MatFormFieldModule, MatButtonModule, MatIconModule, PasswordToggle, RouterLink, FormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register implements OnInit {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private toastrService = inject(ToastrService);
  private router = inject(Router);
  registerLabel = REGISTER_LABEL;
  registerControl = REGISTER_FORM_CONTROL;
  registerForm!: FormGroup;

  ngOnInit(): void {
    this.initializeRegisterForm();
  }

  initializeRegisterForm() {
    this.registerForm = this.fb.group<RegistrationFormInterface>({
      name: this.fb.control('', Validators.required),
      email: this.fb.control('', [Validators.required, Validators.email]),
      phone: this.fb.control('', PhoneNumberValidator),
      roleId: this.fb.control(1),
      password: this.fb.control('', [Validators.required, PasswordStrengthValidator]),
      confirmPassword: this.fb.control('', [Validators.required, PasswordStrengthValidator])
    },
    { validators: this.passwordsMatchValidator });
  }

  passwordsMatchValidator: ValidatorFn = (group: AbstractControl): ValidationErrors | null => {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;
    return password === confirmPassword ? null : { passwordsMismatch: true };
  };

  submit(){
    if(this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    this.http.post<ApiResponse<any>>(API_ENDPOINT_CONSTANTS.AUTHENTICATION.REGISTER, this.registerForm.value).subscribe({
      next: (res) => {
        if(res.success){
          this.toastrService.success(res.message);
          this.router.navigate([`/${ROUTE_CONSTANT.LOGIN}`]);
        }
      },
      error: (err) => this.toastrService.error(err.error.error || 'Something went wrong')
    })
  }
}
