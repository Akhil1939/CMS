import { Form, FormControl } from "@angular/forms";

export interface AddEditMenuItemFormInterface {
  menuItemId: FormControl<number | null>,
  menuId: FormControl<number | null>,
  menuName: FormControl<string | null>,
  menuDesc: FormControl<string | null>,
  price: FormControl<string | null>,
  menuImgLink: FormControl<string | null>,
  imgUrl: FormControl<null>,
  isActive: FormControl<boolean>
}

export const ADD_EDIT_MENU_ITEM_FORMCONTROL = {
  MENU_ITEM_ID: 'menuItemId',
  MENU_ID: 'menuId',
  MENU_NAME: 'menuName',
  MENU_DESC: 'menuDesc',
  PRICE: 'price',
  MENU_IMG_LINK: 'menuImgLink',
  IMG_URL: 'imgUrl',
  IS_ACTIVE: 'isActive'
} as const;

export const ADD_EDIT_MENU_ITEM_LABEL = {
  MENU_ITEM_ID: 'Menu Item Id',
  MENU_ID: 'Select Menu',
  MENU_NAME: 'Title',
  MENU_DESC: 'Description',
  PRICE: 'Price',
  MENU_IMG_LINK: 'Menu Img Link',
  IMG_URL: 'Image',
  IS_ACTIVE: 'Is Active'
} as const;
