import { FormControl } from "@angular/forms";

export interface TableFormInterface {
  tableId: FormControl<number | null>,
  restaurantId: FormControl<number>,
  tableName: FormControl<string | null>,
  tableCapacity: FormControl<number | null>,
  isAvailable: FormControl<boolean>,
  tableImageUrl: FormControl<string | null>,
  imgUrl: FormControl<null>
}

export const TABLE_FORM_CONTROL = {
  TABLE_ID: 'tableId',
  RESTAURANT_ID: 'restaurantId',
  TABLE_NAME: 'tableName',
  TABLE_CAPACITY: 'tableCapacity',
  IS_AVAILABLE: 'isAvailable',
  TABLE_IMAGE_URL: 'tableImageUrl',
  IMG_URL: 'imgUrl'
}

export const TABLE_LABEL = {
  TABLE_ID: 'Table Id',
  RESTAURANT_ID: 'Restaurant Id',
  TABLE_NAME: 'Table Name',
  TABLE_CAPACITY: 'Table Capacity',
  IS_AVAILABLE: 'Is Available',
  TABLE_IMAGE_URL: 'Table Url',
  IMG_URL: 'Upload Image'
}