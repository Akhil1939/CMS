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
  loginForm!: FormGroup;

  ngOnInit(): void {
    this.initializeLoginForm();
  }

  private initializeLoginForm() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
      rememberMe: [false]
    });
  }

  submit() {
    console.log("Form Value - ",this.loginForm.value);
    this.http.post<any>('/api/authentication/login', this.loginForm.value).subscribe({
      next: (res) => {
        console.log(res);
        if(res.success){
          this.router.navigate(['/dashboard']);
        }
      },
      error: (err) => console.log(err)
    });
  }

}
