import { FormControl } from "@angular/forms";

export interface AddEditMenuFormInterface {
  menuId: FormControl<number | null>;
  restaurantId: FormControl<number | null>;
  menuName: FormControl<string | null>;
  description: FormControl<string | null>;
}

export const MENU_FORM_CONTROL = {
  MENU_ID: "menuId",
  RESTURANT_ID: "restaurantId",
  MENU_NAME: "menuName",
  DESCRIPTION: "description"
} as const;

export const MENU_LABLE = {
  MENU_ID: "Menu Id",
  RESTURANT_ID: "Restaurant Id",
  MENU_NAME: "Title",
  DESCRIPTION: "Description"
} as const;
