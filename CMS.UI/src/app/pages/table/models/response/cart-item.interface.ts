export interface CartItem {
  orderItemId?: number;
  orderId?: number;
  menuItemId: number;
  menuItemName: string;
  price: number;
  quantity: number;
  notes?: string;
}