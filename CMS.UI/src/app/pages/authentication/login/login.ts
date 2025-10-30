import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import {MatCheckboxModule} from '@angular/material/checkbox';
import { Router, RouterLink } from '@angular/router';
import { PasswordToggle } from "../../../shared/directives/password-toggle";
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../../../shared/models/api-response.interface';
import { LoginResponse } from './models/login-response.interface';
import { UserService } from '../../../shared/services/user-service';
import { LOGIN_FORM_CONTROL, LOGIN_LABEL, LoginFormInterface } from './models';
import { ToastrService } from 'ngx-toastr';
import { API_ENDPOINT_CONSTANTS, ROUTE_CONSTANT } from '../../../shared/constants';

@Component({
  selector: 'app-login',
  imports: [CommonModule, MatInputModule, MatFormFieldModule, MatButtonModule, ReactiveFormsModule, FormsModule, MatIconModule, MatCheckboxModule, RouterLink, PasswordToggle],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login implements OnInit {
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);
  private router = inject(Router);
  private userService = inject(UserService);
  private toastrService = inject(ToastrService);
  loginLabel = LOGIN_LABEL;
  loginFormControl = LOGIN_FORM_CONTROL;
  loginForm!: FormGroup;

  ngOnInit(): void {
    this.initializeLoginForm();
  }

  private initializeLoginForm() {
    this.loginForm = this.fb.group<LoginFormInterface>({
      email: this.fb.control('', [Validators.required, Validators.email]),
      password: this.fb.control('', Validators.required),
      rememberMe: this.fb.control(false)
    });
  }

  submit() {
    if(this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    this.http.post<ApiResponse<LoginResponse>>(API_ENDPOINT_CONSTANTS.AUTHENTICATION.LOGIN, this.loginForm.value).subscribe({
      next: (res) => {
        if(res.success){
          this.toastrService.success(res.message);
          this.userService.setUser(res.data);
          this.router.navigate([`/${ROUTE_CONSTANT.DASHBOARD}`]);
        }
      },
      error: (err) =>{
        this.toastrService.error(err.error.error || 'Something went wrong')
      }
    });
  }

}
