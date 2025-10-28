import { CartItem } from "./cart-item.interface";

export interface BillInterface {
  orderId: number,
  tableName: string,
  totalAmount: number,
  customerName: string,
  customerEmail: string,
  customerPhoneNo: string,
  orderItems: CartItem[],
  isDiscount: boolean,
  discountPrecentage: number
}