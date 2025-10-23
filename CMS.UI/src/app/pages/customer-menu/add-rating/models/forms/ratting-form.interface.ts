import { FormControl } from "@angular/forms";

export interface ratingFormInterface {
  menuItemId: FormControl<number | null>,
  score: FormControl<number | null>,
  comment: FormControl<string | null>,
  customerName: FormControl<string | null>,
  customerEmail: FormControl<string | null>
}

export const RATING_FORM_CONTROL = {
  MENU_ITEM_ID: 'menuItemId',
  SCORE: 'score',
  COMMENT: 'comment',
  CUSTOMER_NAME: 'customerName',
  CUSTOMER_EMAIL: 'customerEmail'
}

export const RATING_LABEL = {
  MENU_ITEM_ID: 'Menu Item Id',
  SCORE: 'Rating (0-5)',
  COMMENT: 'Comment',
  CUSTOMER_NAME: 'Name',
  CUSTOMER_EMAIL: 'Email'
}
