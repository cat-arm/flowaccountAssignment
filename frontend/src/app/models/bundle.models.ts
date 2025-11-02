export interface BundleDto {
  id: number;
  name: string;
  bundlePrice: number;
  discountType?: 'PERCENT' | 'CONSTANT';
  discountValue?: number;
  priceAfterDiscount?: number;
  bundleSetQuantity: number;
  stockSet?: number; // Available bundle sets
  active: boolean;
  items?: BundleItemDto[];
}

export interface BundleItemDto {
  id: number;
  variantId: number;
  qty: number;
  price: number;
  variantName?: string;
  variantSku?: string;
  stockQty?: number;
}

export interface CreateBundleRequest {
  name: string;
  discountType?: 'PERCENT' | 'CONSTANT';
  discountValue?: number;
  bundleSetQuantity: number;
  active?: boolean;
  items: CreateBundleItemRequest[];
}

export interface CreateBundleItemRequest {
  variantId: number;
  qty: number;
  price: number;
}

export interface UpdateBundleRequest {
  name?: string;
  discountType?: 'PERCENT' | 'CONSTANT';
  discountValue?: number;
  bundleSetQuantity?: number;
  active?: boolean;
  items?: CreateBundleItemRequest[];
}

export interface ReserveBundleRequest {
  qty: number;
}
