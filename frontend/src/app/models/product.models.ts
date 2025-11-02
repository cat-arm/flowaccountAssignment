export interface ProductDto {
  id: number;
  name: string;
  description?: string;
  active: boolean;
  createdAt: string;
  updatedAt: string;
  variantOptions?: VariantOptionDto[];
  productVariants?: ProductVariantDto[];
}

export interface VariantOptionDto {
  id: number;
  name: string;
  values?: VariantOptionValueDto[];
}

export interface VariantOptionValueDto {
  id: number;
  value: string;
}

export interface ProductVariantDto {
  id: number;
  sku: string;
  price: number;
  stockQty: number;
  variantLabel?: string;
  active: boolean;
  isLowStock: boolean;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  active?: boolean;
  variantOptions?: CreateVariantOptionRequest[];
  variants?: CreateProductVariantRequest[];
}

export interface CreateVariantOptionRequest {
  name: string;
  values: string[];
}

export interface CreateProductVariantRequest {
  sku: string;
  price: number;
  stockQty: number;
  optionMap?: { [key: string]: string };
}

export interface UpdateProductRequest {
  name?: string;
  description?: string;
  active?: boolean;
  variantOptions?: CreateVariantOptionRequest[];
}

export interface UpdateVariantRequest {
  price?: number;
  stockQty?: number;
  active?: boolean;
}

export interface AdjustStockRequest {
  delta: number;
  reason: string;
}

export interface BulkCreateVariantsRequest {
  variants: CreateProductVariantRequest[];
}

