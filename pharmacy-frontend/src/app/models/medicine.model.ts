export interface Medicine {
  id: number;
  name: string;
  description?: string;
  price: number;
  stock: number;
  requiresPrescription: boolean;
}

