import { FormControl } from "@angular/forms";

export interface ResturantFormInterface {
  RESTAURANT_NAME: FormControl<string | null>;
  RESTAURANT_START_TIME: FormControl<string | null>;
  RESTAURANT_END_TIME: FormControl<string | null>;
  RESTURANT_DUFFER_TIME_MINUTES: FormControl<number | null>;
}

export const RESTAURANT_FORM_CONTROL = {
  RESTAURANT_NAME: "RESTAURANT_NAME",
  RESTAURANT_START_TIME: "RESTAURANT_START_TIME",
  RESTAURANT_END_TIME: "RESTAURANT_END_TIME",
  RESTURANT_DUFFER_TIME_MINUTES: "RESTURANT_DUFFER_TIME_MINUTES"
}

export const RESTAURANT_LABEL = {
  RESTAURANT_NAME: "Name",
  RESTAURANT_START_TIME: "Start Time",
  RESTAURANT_END_TIME: "End Time",
  RESTURANT_DUFFER_TIME_MINUTES: "Duffer Time (in minutes)"
}
