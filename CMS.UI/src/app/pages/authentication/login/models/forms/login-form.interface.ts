import { FormControl } from "@angular/forms";

export interface LoginFormInterface{
  email: FormControl<string | null>;
  password: FormControl<string | null>;
  rememberMe: FormControl<boolean | null>;
}

export const LOGIN_FORM_CONTROL = {
  EMAIL: 'email',
  PASSWORD: 'password',
  REMEMBERME: 'rememberMe'
} as const;

export const LOGIN_LABEL = {
  EMAIL: 'Email',
  PASSWORD: 'Password',
  REMEMBERME: 'Remember Me'
} as const;
