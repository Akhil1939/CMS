import { CartItem } from "./cart-item.interface";

export interface OrderInterface {
  orderId: number;
  tableId: number;
  totalAmount: number;
  isComplete: boolean;
  orderItems: CartItem[];
}