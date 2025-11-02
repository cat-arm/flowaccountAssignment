import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  ProductVariantDto,
  UpdateVariantRequest,
  AdjustStockRequest,
} from '../models/product.models';
import { PagedResult } from '../models/common.models';

@Injectable({
  providedIn: 'root',
})
export class VariantService {
  private apiUrl = `${environment.apiUrl}/variants`;

  constructor(private http: HttpClient) {}

  getVariants(
    search?: string,
    showLowStock?: boolean,
    showSoldOut?: boolean,
    pageNumber: number = 1,
    pageSize: number = 10
  ): Observable<PagedResult<ProductVariantDto>> {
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

    return this.http.get<PagedResult<ProductVariantDto>>(this.apiUrl, { params });
  }

  getVariantById(id: number): Observable<ProductVariantDto> {
    return this.http.get<ProductVariantDto>(`${this.apiUrl}/${id}`);
  }

  updateVariant(id: number, request: UpdateVariantRequest): Observable<ProductVariantDto> {
    return this.http.put<ProductVariantDto>(`${this.apiUrl}/${id}`, request);
  }

  adjustStock(id: number, request: AdjustStockRequest): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/stock`, request);
  }
}
