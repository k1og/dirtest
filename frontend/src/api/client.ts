import type {
  ProductResponse,
  ProductCreateRequest,
  ProductTypeResponse,
  ProductTypeCreateRequest,
  CartResponse,
  CartAddRequest,
  CartRemoveRequest,
  PurchaseFromCartRequest,
  StockReportDto,
} from '../types/api';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

class ApiClient {
  private async request<T>(
    endpoint: string,
    options?: RequestInit
  ): Promise<T> {
    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
      headers: {
        'Content-Type': 'application/json',
        ...options?.headers,
      },
      ...options,
    });

    if (!response.ok) {
      throw new Error(`API Error: ${response.status} ${response.statusText}`);
    }

    return response.json();
  }

  async getProducts(): Promise<ProductResponse[]> {
    return this.request<ProductResponse[]>('/product');
  }

  async getProductById(id: number): Promise<ProductResponse> {
    return this.request<ProductResponse>(`/product/${id}`);
  }

  async getProductByBarcode(barcode: string): Promise<ProductResponse> {
    return this.request<ProductResponse>(`/product/barcode/${barcode}`);
  }

  async createProduct(data: ProductCreateRequest): Promise<ProductResponse> {
    return this.request<ProductResponse>('/product', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async updateProduct(
    id: number,
    data: ProductCreateRequest
  ): Promise<ProductResponse> {
    return this.request<ProductResponse>(`/product/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  }

  async deleteProduct(id: number): Promise<void> {
    return this.request<void>(`/product/${id}`, {
      method: 'DELETE',
    });
  }

  async getStockReport(
    type?: string,
    size?: string
  ): Promise<StockReportDto> {
    const params = new URLSearchParams();
    if (type) params.append('type', type);
    if (size) params.append('size', size);
    const query = params.toString();
    return this.request<StockReportDto>(
      `/product/report/stock${query ? `?${query}` : ''}`
    );
  }

  async getProductTypes(): Promise<ProductTypeResponse[]> {
    return this.request<ProductTypeResponse[]>('/producttype');
  }

  async getProductTypeById(id: number): Promise<ProductTypeResponse> {
    return this.request<ProductTypeResponse>(`/producttype/${id}`);
  }

  async getProductTypeByName(name: string): Promise<ProductTypeResponse> {
    return this.request<ProductTypeResponse>(`/producttype/name/${name}`);
  }

  async createProductType(
    data: ProductTypeCreateRequest
  ): Promise<ProductTypeResponse> {
    return this.request<ProductTypeResponse>('/producttype', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async updateProductType(
    id: number,
    data: ProductTypeCreateRequest
  ): Promise<ProductTypeResponse> {
    return this.request<ProductTypeResponse>(`/producttype/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  }

  async deleteProductType(id: number): Promise<void> {
    return this.request<void>(`/producttype/${id}`, {
      method: 'DELETE',
    });
  }

  async getCart(customerId: string): Promise<CartResponse> {
    return this.request<CartResponse>(`/cart/${customerId}`);
  }

  async addToCart(data: CartAddRequest): Promise<{ message: string }> {
    return this.request<{ message: string }>('/cart/add', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async removeFromCart(
    data: CartRemoveRequest
  ): Promise<{ message: string }> {
    return this.request<{ message: string }>('/cart/remove', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }

  async purchaseFromCart(
    data: PurchaseFromCartRequest
  ): Promise<{ message: string }> {
    return this.request<{ message: string }>('/purchase', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  }
}

export const apiClient = new ApiClient();
