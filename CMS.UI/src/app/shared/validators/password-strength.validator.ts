import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const PasswordStrengthValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {
  const value: string = control.value || '';
  if (!value) return null;
  const errors: ValidationErrors = {};

  if (!/[A-Z]/.test(value)) errors['noUpperCase'] = true;
  else if (!/[a-z]/.test(value)) errors['noLowerCase'] = true;
  else if (!/[!@#$%^&*(),.?":{}|<>]/.test(value)) errors['noSpecialChar'] = true;
  else if (value.length < 8) errors['tooShort'] = true;

  return Object.keys(errors).length ? errors : null;
};
