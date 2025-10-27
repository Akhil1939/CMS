import { FormControl } from "@angular/forms"

export interface CustomerOTPFormInterface {
  customerOrderId: FormControl<number | null>,
  oTP: FormControl<string | null>
}

export const CustomerOTPFormLabel = {
  CUSTOMER_ORDER_ID: "Customer Order Id",
  OTP: "OTP"
}

export const CustomerOTPFormControl = {
  CUSTOMER_ORDER_ID: "customerOrderId",
  OTP: "oTP"
}