import { MenuItemInterface } from "./menu-item.interface";

export interface MenuInterface{
  menuId: number,
  restaurantId: number,
  menuName: string,
  description?: string,
  isActive: boolean,
  menuItems: MenuItemInterface[]
}
