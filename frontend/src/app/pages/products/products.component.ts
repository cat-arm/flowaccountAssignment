import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ProductService } from '../../services/product.service';
import {
  ProductDto,
  CreateProductRequest,
  UpdateProductRequest,
} from '../../models/product.models';
import { PagedResult } from '../../models/common.models';
import { ProductDialogComponent } from '../../components/product-dialog/product-dialog.component';
import { GenerateVariantsDialogComponent } from '../../components/generate-variants-dialog/generate-variants-dialog.component';
import { ConfirmDialogComponent } from '../../components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-products',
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
    MatCheckboxModule,
    MatSnackBarModule,
    MatCardModule,
    MatExpansionModule,
    MatProgressSpinnerModule,
  ],
  template: `
    <div class="products-container">
      <div class="header">
        <h1>Products</h1>
        <button mat-raised-button color="primary" (click)="openCreateDialog()">
          <mat-icon>add</mat-icon>
          Create Product
        </button>
      </div>

      <mat-card *ngIf="loading" class="loading-card">
        <mat-spinner diameter="40"></mat-spinner>
        <p>Loading products...</p>
      </mat-card>

      <div *ngIf="!loading">
        <div class="filter-section">
          <mat-form-field class="search-field">
            <mat-label>Search</mat-label>
            <input
              matInput
              [(ngModel)]="searchTerm"
              (ngModelChange)="onSearchChange($event)"
              placeholder="Search by name or SKU"
            />
            <mat-icon matSuffix>search</mat-icon>
          </mat-form-field>
        </div>

        <p
          *ngIf="!loading && products.length === 0 && searchTerm && searchTerm.trim().length > 0"
          class="no-data-message"
        >
          No data found
        </p>
        <table *ngIf="products.length > 0" mat-table [dataSource]="products" class="products-table">
          <ng-container matColumnDef="id">
            <th mat-header-cell *matHeaderCellDef>ID</th>
            <td mat-cell *matCellDef="let product">{{ product.id }}</td>
          </ng-container>

          <ng-container matColumnDef="name">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let product">{{ product.name }}</td>
          </ng-container>

          <ng-container matColumnDef="description">
            <th mat-header-cell *matHeaderCellDef>Description</th>
            <td mat-cell *matCellDef="let product">{{ product.description || '-' }}</td>
          </ng-container>

          <ng-container matColumnDef="active">
            <th mat-header-cell *matHeaderCellDef>Active</th>
            <td mat-cell *matCellDef="let product">
              <mat-icon [class]="product.active ? 'active' : 'inactive'">
                {{ product.active ? 'check_circle' : 'cancel' }}
              </mat-icon>
            </td>
          </ng-container>

          <ng-container matColumnDef="variants">
            <th mat-header-cell *matHeaderCellDef>Variants</th>
            <td mat-cell *matCellDef="let product">
              {{ product.productVariants?.length || 0 }}
            </td>
          </ng-container>

          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let product">
              <button mat-icon-button (click)="openEditDialog(product)">
                <mat-icon>edit</mat-icon>
              </button>
              <button mat-icon-button (click)="openGenerateVariantsDialog(product)">
                <mat-icon>category</mat-icon>
              </button>
              <button mat-icon-button (click)="deleteProduct(product.id)" color="warn">
                <mat-icon>delete</mat-icon>
              </button>
            </td>
          </ng-container>

          <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
          <tr mat-row *matRowDef="let row; columns: displayedColumns"></tr>
        </table>

        <mat-paginator
          [length]="totalCount"
          [pageSize]="pageSize"
          [pageIndex]="pageIndex"
          [pageSizeOptions]="[5, 10, 20, 50]"
          (page)="onPageChange($event)"
        >
        </mat-paginator>

        <mat-expansion-panel *ngFor="let product of products" class="variant-panel">
          <mat-expansion-panel-header>
            <mat-panel-title> {{ product.name }} - Variants </mat-panel-title>
          </mat-expansion-panel-header>
          <table
            mat-table
            [dataSource]="product.productVariants || []"
            *ngIf="product.productVariants && product.productVariants.length > 0"
          >
            <ng-container matColumnDef="sku">
              <th mat-header-cell *matHeaderCellDef>SKU</th>
              <td mat-cell *matCellDef="let variant">{{ variant.sku }}</td>
            </ng-container>
            <ng-container matColumnDef="price">
              <th mat-header-cell *matHeaderCellDef>Price</th>
              <td mat-cell *matCellDef="let variant">{{ variant.price | currency }}</td>
            </ng-container>
            <ng-container matColumnDef="stockQty">
              <th mat-header-cell *matHeaderCellDef>Stock</th>
              <td mat-cell *matCellDef="let variant">{{ variant.stockQty }}</td>
            </ng-container>
            <ng-container matColumnDef="variantLabel">
              <th mat-header-cell *matHeaderCellDef>Label</th>
              <td mat-cell *matCellDef="let variant">{{ variant.variantLabel || '-' }}</td>
            </ng-container>
            <tr mat-header-row *matHeaderRowDef="variantColumns"></tr>
            <tr mat-row *matRowDef="let row; columns: variantColumns"></tr>
          </table>
          <p *ngIf="!product.productVariants || product.productVariants.length === 0">
            No variants
          </p>
        </mat-expansion-panel>
      </div>
    </div>
  `,
  styles: [
    `
      .products-container {
        padding: 24px;
      }
      .header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 24px;
      }
      h1 {
        margin: 0;
      }
      .products-table {
        width: 100%;
        margin-bottom: 16px;
      }
      .loading-card {
        text-align: center;
        padding: 40px;
      }
      .active {
        color: green;
      }
      .inactive {
        color: red;
      }
      .variant-panel {
        margin-top: 16px;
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
      .no-data-message {
        text-align: center;
        padding: 40px;
        color: #666;
        font-size: 16px;
      }
    `,
  ],
})
export class ProductsComponent implements OnInit, OnDestroy {
  products: ProductDto[] = [];
  displayedColumns: string[] = ['id', 'name', 'description', 'active', 'variants', 'actions'];
  variantColumns: string[] = ['sku', 'price', 'stockQty', 'variantLabel'];
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';
  loading = false;
  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private productService: ProductService,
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
        this.loadProducts();
      });

    this.loadProducts();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadProducts() {
    this.loading = true;
    this.productService
      .getProducts(
        this.searchTerm || undefined,
        undefined,
        undefined,
        this.pageIndex + 1,
        this.pageSize
      )
      .subscribe({
        next: (result: PagedResult<ProductDto>) => {
          this.products = result.data;
          this.totalCount = result.totalCount;
          this.loading = false;
        },
        error: (err) => {
          this.snackBar.open('Error loading products', 'Close', { duration: 3000 });
          this.loading = false;
        },
      });
  }

  onSearchChange(searchTerm: string) {
    this.searchSubject.next(searchTerm);
  }

  onPageChange(event: PageEvent) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadProducts();
  }

  openCreateDialog() {
    const dialogRef = this.dialog.open(ProductDialogComponent, {
      width: '500px',
      data: { product: null },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadProducts();
      }
    });
  }

  openEditDialog(product: ProductDto) {
    const dialogRef = this.dialog.open(ProductDialogComponent, {
      width: '500px',
      data: { product },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadProducts();
      }
    });
  }

  openGenerateVariantsDialog(product: ProductDto) {
    const dialogRef = this.dialog.open(GenerateVariantsDialogComponent, {
      width: '700px',
      data: { product },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadProducts();
      }
    });
  }

  deleteProduct(id: number) {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Delete Product',
        message: 'Are you sure you want to delete this product?',
      },
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.productService.deleteProduct(id).subscribe({
          next: () => {
            this.snackBar.open('Product deleted successfully', 'Close', { duration: 3000 });
            this.loadProducts();
          },
          error: (err) => {
            this.snackBar.open('Error deleting product', 'Close', { duration: 3000 });
          },
        });
      }
    });
  }
}
