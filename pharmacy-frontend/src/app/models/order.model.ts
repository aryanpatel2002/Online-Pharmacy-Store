export interface OrderItem {
  medicineId: number;
  quantity: number;
  price: number;
  medicine?: {
    id: number;
    name: string;
    price: number;
  };
}

export interface Order {
  id: number;
  userId: number;
  orderDate: string;
  status: string;
  totalAmount: number;
  prescriptionId?: number;
  items: OrderItem[];
}

export interface OrderRequest {
  userId: number;
  prescriptionId?: number;
  items: {
    medicineId: number;
    quantity: number;
    price: number;
  }[];
}
