import { Form, FormControl } from "@angular/forms";

export interface BookingFormInterface {
  restaurantId: FormControl<number | null>,
  customerName: FormControl<string | null>,
  customerPhoneNo: FormControl<string | null>,
  customerEmail: FormControl<string | null>,
  tableId: FormControl<number | null>,
  startTime: FormControl<string | null>,
  endTime: FormControl<string | null>,
  bookingdate: FormControl<string | null>
}

export const BOOKING_FORM_CONTROL = {
  RETAURANT_ID: 'restaurantId',
  CUSTOMER_NAME: 'customerName',
  CUSTOMER_PHONE_NO: 'customerPhoneNo',
  CUSTOMER_EMAIL: 'customerEmail',
  TABLE_ID: 'tableId',
  START_TIME: 'startTime',
  END_TIME: 'endTime',
  BOOKING_DATE: 'bookingdate'
}

export const BOOKING_FORM_LABEL = {
  RETAURANT_ID: 'Restaurant Id',
  CUSTOMER_NAME: 'Name',
  CUSTOMER_PHONE_NO: 'Phone No',
  CUSTOMER_EMAIL: 'Email',
  TABLE_ID: 'Table Id',
  START_TIME: 'Start Time',
  END_TIME: 'End Time',
  BOOKING_DATE: 'Booking Date'
}
