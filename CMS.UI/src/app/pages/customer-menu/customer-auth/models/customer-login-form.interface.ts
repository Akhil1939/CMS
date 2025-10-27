import { FormControl } from "@angular/forms"

export interface CustomerLoginFormInterface {
  customerName: FormControl<string | null>,
  customerPhoneNo: FormControl<string | null>,
  customerEmail: FormControl<string | null>
}

export const CustomerLoginFormLabel = {
  CUSTOMER_NAME: 'Name',
  CUSTOMER_PHONE_NO: 'Phone No',
  CUSTOMER_EMAIL: 'Email'
}

export const CustomerLoginFormControl = {
  CUSTOMER_NAME: 'customerName',
  CUSTOMER_PHONE_NO: 'customerPhoneNo',
  CUSTOMER_EMAIL: 'customerEmail'
}