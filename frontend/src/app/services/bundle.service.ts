import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { BundleDto, CreateBundleRequest, UpdateBundleRequest, ReserveBundleRequest } from '../models/bundle.models';
import { PagedResult } from '../models/common.models';

@Injectable({
  providedIn: 'root'
})
export class BundleService {
  private apiUrl = `${environment.apiUrl}/bundles`;

  constructor(private http: HttpClient) {}

  getBundles(search?: string, pageNumber: number = 1, pageSize: number = 10): Observable<PagedResult<BundleDto>> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());
    
    if (search) {
      params = params.set('search', search);
    }

    return this.http.get<PagedResult<BundleDto>>(this.apiUrl, { params });
  }

  getBundleById(id: number): Observable<BundleDto> {
    return this.http.get<BundleDto>(`${this.apiUrl}/${id}`);
  }

  createBundle(request: CreateBundleRequest): Observable<BundleDto> {
    return this.http.post<BundleDto>(this.apiUrl, request);
  }

  updateBundle(id: number, request: UpdateBundleRequest): Observable<BundleDto> {
    return this.http.put<BundleDto>(`${this.apiUrl}/${id}`, request);
  }

  deleteBundle(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  getBundleStock(id: number, warehouseId?: number): Observable<{ stock: number }> {
    let params = new HttpParams();
    if (warehouseId) {
      params = params.set('warehouseId', warehouseId.toString());
    }
    return this.http.get<{ stock: number }>(`${this.apiUrl}/${id}/stock`, { params });
  }

  reserveBundle(id: number, request: ReserveBundleRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${id}/reserve`, request);
  }
}

