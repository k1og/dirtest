export interface ProductResponse {
  id: number;
  barcode: string;
  price: number;
  color: string;
  size: string;
  productTypeId: number;
  productTypeName: string;
  quantity: number;
}

export interface ProductCreateRequest {
  barcode: string;
  price: number;
  color: string;
  size: string;
  productTypeId: number;
  quantity: number;
}

export interface ProductTypeResponse {
  id: number;
  name: string;
}

export interface ProductTypeCreateRequest {
  name: string;
}

export interface CartItemResponse {
  id: number;
  barcode: string;
  type: string;
  size: string;
  color: string;
  price: number;
  quantity: number;
}

export interface CartResponse {
  customerId: string;
  items: CartItemResponse[];
}

export interface CartAddRequest {
  customerId: string;
  barcode: string;
  quantity: number;
}

export interface CartRemoveRequest {
  customerId: string;
  barcode: string;
  quantity: number;
}

export interface PurchaseFromCartRequest {
  customerId: string;
}

export interface StockReportItemDto {
  id: number;
  barcode: string;
  type: string;
  size: string;
  color: string;
  price: number;
  quantity: number;
}

export interface StockReportDto {
  items: StockReportItemDto[];
}
