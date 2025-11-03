import { FormControl } from "@angular/forms";

export interface RegistrationFormInterface {
  name: FormControl<string | null>;
  email: FormControl<string | null>;
  phone: FormControl<string | null>;
  roleId: FormControl<number | null>;
  password: FormControl<string | null>;
  confirmPassword: FormControl<string | null>;
}


export const REGISTER_FORM_CONTROL = {
  NAME: 'name',
  EMAIL: 'email',
  PHONE: 'phone',
  PASSWORD: 'password',
  CONFIRMPASSWORD: 'confirmPassword'
} as const;

export const REGISTER_LABEL = {
  NAME: 'Name',
  EMAIL: 'Email',
  PHONE: 'Phone No.',
  PASSWORD: 'Password',
  CONFIRMPASSWORD: 'Confirm Password'
} as const;
