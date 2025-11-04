export interface Product {
  id: number;
  name: string;
  description: string;
  sku: string;
  sourcedPrice: number;
  sellingPrice: number;
  profitMargin: number;
  category: string;
  brand: string;
  supplier: string;
  stockQuantity: number;
  reorderLevel: number;
  createdDate: Date;
  updatedDate: Date;
  isActive: boolean;
}

export interface CreateProductRequest {
  name: string;
  description: string;
  sku: string;
  sourcedPrice: number;
  sellingPrice: number;
  category: string;
  brand: string;
  supplier: string;
  stockQuantity: number;
  reorderLevel: number;
}