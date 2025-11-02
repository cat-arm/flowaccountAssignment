import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReactiveFormsModule } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatBadgeModule } from '@angular/material/badge';
import { VariantService } from '../../services/variant.service';
import {
  ProductVariantDto,
  UpdateVariantRequest,
  AdjustStockRequest,
} from '../../models/product.models';
import { PagedResult } from '../../models/common.models';
import { AdjustStockDialogComponent } from '../../components/adjust-stock-dialog/adjust-stock-dialog.component';

@Component({
  selector: 'app-variants',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSnackBarModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatTooltipModule,
    MatCheckboxModule,
    MatBadgeModule,
  ],
  template: `
    <div class="variants-container">
      <div class="header">
        <h1>Variants</h1>
      </div>

      <mat-card *ngIf="loading" class="loading-card">
        <mat-spinner diameter="40"></mat-spinner>
        <p>Loading variants...</p>
      </mat-card>

      <div *ngIf="!loading">
        <div class="filter-section">
          <mat-form-field class="search-field">
            <mat-label>Search</mat-label>
            <input
              matInput
              [(ngModel)]="searchTerm"
              (ngModelChange)="onSearchChange($event)"
              placeholder="Search by SKU"
            />
            <mat-icon matSuffix>search</mat-icon>
          </mat-form-field>
          <mat-checkbox
            [(ngModel)]="showOnlyLowStock"
            (change)="applyFilters()"
            class="filter-checkbox"
          >
            Show low stock
          </mat-checkbox>
          <mat-checkbox [(ngModel)]="showSoldOut" (change)="applyFilters()" class="filter-checkbox">
            Show sold out
          </mat-checkbox>
        </div>

        <div class="legend">
          <div class="legend-item">
            <mat-icon class="legend-icon low-stock-icon">warning</mat-icon>
            <span>Low stock (&lt;3)</span>
          </div>
          <div class="legend-item">
            <span class="sold-out-badge">Sold out</span>
            <span>Sold out (0 stock)</span>
          </div>
        </div>

        <p
          *ngIf="!loading && variants.length === 0 && searchTerm && searchTerm.trim().length > 0"
          class="no-data-message"
        >
          No data found
        </p>
        <table *ngIf="variants.length > 0" mat-table [dataSource]="variants" class="variants-table">
          <ng-container matColumnDef="id">
            <th mat-header-cell *matHeaderCellDef>ID</th>
            <td mat-cell *matCellDef="let variant">{{ variant.id }}</td>
          </ng-container>

          <ng-container matColumnDef="sku">
            <th mat-header-cell *matHeaderCellDef>SKU</th>
            <td mat-cell *matCellDef="let variant">{{ variant.sku }}</td>
          </ng-container>

          <ng-container matColumnDef="price">
            <th mat-header-cell *matHeaderCellDef>Price</th>
            <td mat-cell *matCellDef="let variant">
              <input
                matInput
                type="number"
                [value]="variant.price"
                (blur)="updatePrice(variant.id, $event)"
              />
            </td>
          </ng-container>

          <ng-container matColumnDef="stockQty">
            <th mat-header-cell *matHeaderCellDef>Stock</th>
            <td
              mat-cell
              *matCellDef="let variant"
              [class]="
                variant.stockQty === 0
                  ? 'sold-out-cell'
                  : variant.isLowStock
                    ? 'low-stock-cell'
                    : ''
              "
            >
              <div class="stock-cell-content">
                <span
                  *ngIf="variant.stockQty === 0 && editingSoldOutId !== variant.id"
                  class="sold-out-text"
                  (click)="editSoldOutStock(variant)"
                >
                  Sold Out
                </span>
                <input
                  *ngIf="variant.stockQty > 0 || editingSoldOutId === variant.id"
                  matInput
                  type="number"
                  [value]="variant.stockQty"
                  (blur)="updateStock(variant.id, $event)"
                  (keyup.enter)="updateStock(variant.id, $event)"
                  (keyup.escape)="editingSoldOutId = null"
                  [class.low-stock-input]="variant.isLowStock && variant.stockQty > 0"
                  [class.sold-out-input]="variant.stockQty === 0"
                  #stockInput
                />
                <mat-icon
                  *ngIf="variant.isLowStock && variant.stockQty > 0"
                  class="warning-icon"
                  matTooltip="Low stock (&lt;3)"
                  >warning</mat-icon
                >
              </div>
            </td>
          </ng-container>

          <ng-container matColumnDef="variantLabel">
            <th mat-header-cell *matHeaderCellDef>Label</th>
            <td mat-cell *matCellDef="let variant">{{ variant.variantLabel || '-' }}</td>
          </ng-container>

          <ng-container matColumnDef="active">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let variant">
              <span [class]="variant.active ? 'active' : 'inactive'">
                {{ variant.active ? 'Active' : 'Inactive' }}
              </span>
            </td>
          </ng-container>

          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let variant">
              <button
                mat-icon-button
                (click)="toggleActive(variant)"
                [title]="variant.active ? 'Deactivate' : 'Activate'"
                [color]="variant.active ? 'warn' : 'primary'"
              >
                <mat-icon>{{ variant.active ? 'toggle_on' : 'toggle_off' }}</mat-icon>
              </button>
              <button mat-icon-button (click)="openAdjustStockDialog(variant)" title="Adjust Stock">
                <mat-icon>inventory</mat-icon>
              </button>
            </td>
          </ng-container>

          <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
          <tr
            mat-row
            *matRowDef="let row; columns: displayedColumns"
            [class.sold-out-row]="row.stockQty === 0"
          ></tr>
        </table>

        <mat-paginator
          [length]="totalCount"
          [pageSize]="pageSize"
          [pageIndex]="pageIndex"
          [pageSizeOptions]="[5, 10, 20, 50]"
          (page)="onPageChange($event)"
        >
        </mat-paginator>
      </div>
    </div>
  `,
  styles: [
    `
      .variants-container {
        padding: 24px;
      }
      .header {
        margin-bottom: 24px;
      }
      h1 {
        margin: 0;
      }
      .filter-section {
        display: flex;
        align-items: center;
        justify-content: flex-start;
        gap: 16px;
        margin-bottom: 16px;
      }
      .search-field {
        flex: 1;
        min-width: 350px;
      }
      .search-field ::ng-deep .mat-mdc-text-field-wrapper {
        width: 100%;
      }
      .search-field ::ng-deep .mat-mdc-form-field-infix {
        width: 100%;
      }
      .search-field input {
        width: 100%;
      }
      .filter-checkbox {
        white-space: nowrap;
        display: flex;
        align-items: center;
        margin-top: 0;
      }
      .legend {
        display: flex;
        gap: 24px;
        margin-bottom: 16px;
        padding: 12px;
        background-color: #f5f5f5;
        border-radius: 4px;
        font-size: 14px;
      }
      .legend-item {
        display: flex;
        align-items: center;
        gap: 8px;
      }
      .legend-icon {
        font-size: 20px;
        width: 20px;
        height: 20px;
      }
      .low-stock-icon {
        color: #f44336;
      }
      .sold-out-badge {
        background-color: #f44336 !important;
        color: white !important;
        font-size: 12px;
        height: 24px;
        padding: 0 8px;
        display: inline-block;
        border-radius: 12px;
        line-height: 24px;
      }
      .variants-table {
        width: 100%;
        margin-bottom: 16px;
      }
      .loading-card {
        text-align: center;
        padding: 40px;
      }
      .active {
        background-color: green;
        color: white;
        display: inline-block;
        padding: 4px 12px;
        border-radius: 12px;
        font-size: 12px;
      }
      .inactive {
        background-color: red;
        color: white;
        display: inline-block;
        padding: 4px 12px;
        border-radius: 12px;
        font-size: 12px;
      }
      input {
        width: 80px;
      }
      .stock-cell-content {
        display: flex;
        align-items: center;
        gap: 8px;
      }
      .low-stock-cell {
        color: #f44336;
      }
      .low-stock-input {
        color: #f44336;
        font-weight: 500;
      }
      .warning-icon {
        color: #f44336;
        font-size: 20px;
        width: 20px;
        height: 20px;
      }
      .sold-out-cell {
        color: #f44336;
        font-weight: 500;
      }
      .sold-out-input {
        color: #f44336;
        font-weight: 500;
      }
      .sold-out-text {
        color: #f44336;
        font-weight: 500;
        padding: 4px 8px;
        margin-right: 8px;
        cursor: pointer;
        user-select: none;
      }
      .sold-out-text:hover {
        text-decoration: underline;
      }
      .sold-out-row {
        opacity: 0.7;
      }
      .no-data-message {
        text-align: center;
        padding: 40px;
        color: #666;
        font-size: 16px;
      }
    `,
  ],
})
export class VariantsComponent implements OnInit, OnDestroy {
  variants: ProductVariantDto[] = [];
  displayedColumns: string[] = [
    'id',
    'sku',
    'price',
    'stockQty',
    'variantLabel',
    'active',
    'actions',
  ];
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';
  loading = false;
  showOnlyLowStock = false;
  showSoldOut = false;
  editingSoldOutId: number | null = null;
  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private variantService: VariantService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    // Setup debounce for search
    this.searchSubject
      .pipe(debounceTime(1000), distinctUntilChanged(), takeUntil(this.destroy$))
      .subscribe((searchTerm) => {
        this.searchTerm = searchTerm;
        this.pageIndex = 0;
        this.loadVariants();
      });

    this.loadVariants();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadVariants() {
    this.loading = true;
    // Send filter parameters to API for server-side filtering
    const showLowStock = this.showOnlyLowStock ? true : undefined;
    const showSoldOut = this.showSoldOut ? true : undefined;

    this.variantService
      .getVariants(
        this.searchTerm || undefined,
        showLowStock,
        showSoldOut,
        this.pageIndex + 1,
        this.pageSize
      )
      .subscribe({
        next: (result: PagedResult<ProductVariantDto>) => {
          this.variants = result.data;
          this.totalCount = result.totalCount;
          this.loading = false;
        },
        error: (err) => {
          this.snackBar.open('Error loading variants', 'Close', { duration: 3000 });
          this.loading = false;
        },
      });
  }

  applyFilters() {
    // Reset to first page when filters change
    this.pageIndex = 0;
    // Reload data with current filters
    this.loadVariants();
  }

  onSearchChange(searchTerm: string) {
    this.searchSubject.next(searchTerm);
  }

  onPageChange(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadVariants();
  }

  updatePrice(id: number, event: any) {
    const price = parseFloat(event.target.value);
    if (!isNaN(price) && price >= 0) {
      const request: UpdateVariantRequest = { price };
      this.variantService.updateVariant(id, request).subscribe({
        next: () => {
          this.snackBar.open('Price updated', 'Close', { duration: 2000 });
          this.loadVariants();
        },
        error: () => this.snackBar.open('Error updating price', 'Close', { duration: 3000 }),
      });
    }
  }

  updateStock(id: number, event: any) {
    const stockQty = parseInt(event.target.value);
    if (!isNaN(stockQty) && stockQty >= 0) {
      const request: UpdateVariantRequest = { stockQty };
      this.variantService.updateVariant(id, request).subscribe({
        next: () => {
          this.snackBar.open('Stock updated', 'Close', { duration: 2000 });
          this.editingSoldOutId = null;
          this.loadVariants();
        },
        error: () => {
          this.snackBar.open('Error updating stock', 'Close', { duration: 3000 });
          this.editingSoldOutId = null;
        },
      });
    } else {
      this.editingSoldOutId = null;
    }
  }

  editSoldOutStock(variant: ProductVariantDto) {
    this.editingSoldOutId = variant.id;
  }

  toggleActive(variant: ProductVariantDto) {
    const newActiveStatus = !variant.active;
    const request: UpdateVariantRequest = { active: newActiveStatus };
    this.variantService.updateVariant(variant.id, request).subscribe({
      next: () => {
        this.snackBar.open(`Variant ${newActiveStatus ? 'activated' : 'deactivated'}`, 'Close', {
          duration: 2000,
        });
        this.loadVariants();
      },
      error: () => this.snackBar.open('Error updating status', 'Close', { duration: 3000 }),
    });
  }

  openAdjustStockDialog(variant: ProductVariantDto) {
    const dialogRef = this.dialog.open(AdjustStockDialogComponent, {
      width: '400px',
      data: { variant },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadVariants();
      }
    });
  }
}
