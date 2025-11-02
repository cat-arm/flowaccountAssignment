import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  ProductDto,
  CreateProductRequest,
  UpdateProductRequest,
  BulkCreateVariantsRequest,
  ProductVariantDto,
} from '../models/product.models';
import { PagedResult } from '../models/common.models';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private apiUrl = `${environment.apiUrl}/products`;

  constructor(private http: HttpClient) {}

  getProducts(
    search?: string,
    showLowStock?: boolean,
    showSoldOut?: boolean,
    pageNumber: number = 1,
    pageSize: number = 10
  ): Observable<PagedResult<ProductDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    if (search) {
      params = params.set('search', search);
    }

    if (showLowStock !== undefined && showLowStock !== null) {
      params = params.set('showLowStock', showLowStock.toString());
    }

    if (showSoldOut !== undefined && showSoldOut !== null) {
      params = params.set('showSoldOut', showSoldOut.toString());
    }

    return this.http.get<PagedResult<ProductDto>>(this.apiUrl, { params });
  }

  getProductById(id: number): Observable<ProductDto> {
    return this.http.get<ProductDto>(`${this.apiUrl}/${id}`);
  }

  createProduct(request: CreateProductRequest): Observable<ProductDto> {
    return this.http.post<ProductDto>(this.apiUrl, request);
  }

  updateProduct(id: number, request: UpdateProductRequest): Observable<ProductDto> {
    return this.http.put<ProductDto>(`${this.apiUrl}/${id}`, request);
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  bulkCreateVariants(
    productId: number,
    request: BulkCreateVariantsRequest
  ): Observable<ProductVariantDto[]> {
    return this.http.post<ProductVariantDto[]>(
      `${this.apiUrl}/${productId}/variants:bulk`,
      request
    );
  }
}
