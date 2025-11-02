import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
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
import { BundleService } from '../../services/bundle.service';
import { BundleDto, CreateBundleRequest, UpdateBundleRequest } from '../../models/bundle.models';
import { PagedResult } from '../../models/common.models';
import { BundleDialogComponent } from '../../components/bundle-dialog/bundle-dialog.component';
import { ConfirmDialogComponent } from '../../components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-bundles',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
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
  ],
  template: `
    <div class="bundles-container">
      <div class="header">
        <h1>Bundles</h1>
        <button mat-raised-button color="primary" (click)="openCreateDialog()">
          <mat-icon>add</mat-icon>
          Create Bundle
        </button>
      </div>

      <mat-card *ngIf="loading" class="loading-card">
        <mat-spinner diameter="40"></mat-spinner>
        <p>Loading bundles...</p>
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
          *ngIf="!loading && bundles.length === 0 && searchTerm && searchTerm.trim().length > 0"
          class="no-data-message"
        >
          No data found
        </p>
        <table *ngIf="bundles.length > 0" mat-table [dataSource]="bundles" class="bundles-table">
          <ng-container matColumnDef="id">
            <th mat-header-cell *matHeaderCellDef>ID</th>
            <td mat-cell *matCellDef="let bundle">{{ bundle.id }}</td>
          </ng-container>

          <ng-container matColumnDef="name">
            <th mat-header-cell *matHeaderCellDef>Name</th>
            <td mat-cell *matCellDef="let bundle">{{ bundle.name }}</td>
          </ng-container>

          <ng-container matColumnDef="bundlePrice">
            <th mat-header-cell *matHeaderCellDef>Price</th>
            <td mat-cell *matCellDef="let bundle">
              {{ bundle.bundlePrice | currency }}
              <span
                *ngIf="bundle.discountType && bundle.discountValue && bundle.discountValue > 0"
                class="discount-text"
              >
                (after discount
                {{
                  bundle.discountType === 'PERCENT'
                    ? bundle.discountValue + '%'
                    : (bundle.discountValue | currency)
                }})
              </span>
            </td>
          </ng-container>

          <ng-container matColumnDef="stockSet">
            <th mat-header-cell *matHeaderCellDef>Stock (set)</th>
            <td mat-cell *matCellDef="let bundle">
              {{ bundle.stockSet !== undefined ? bundle.stockSet : '-' }}
            </td>
          </ng-container>

          <ng-container matColumnDef="active">
            <th mat-header-cell *matHeaderCellDef>Status</th>
            <td mat-cell *matCellDef="let bundle">
              <span [class]="bundle.active ? 'active' : 'inactive'">
                {{ bundle.active ? 'Active' : 'Inactive' }}
              </span>
            </td>
          </ng-container>

          <ng-container matColumnDef="actions">
            <th mat-header-cell *matHeaderCellDef>Actions</th>
            <td mat-cell *matCellDef="let bundle">
              <button mat-icon-button (click)="openEditDialog(bundle)">
                <mat-icon>edit</mat-icon>
              </button>
              <button mat-icon-button (click)="deleteBundle(bundle.id)" color="warn">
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
      </div>
    </div>
  `,
  styles: [
    `
      .bundles-container {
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
      .filter-section {
        display: flex;
        align-items: center;
        justify-content: flex-start;
        gap: 16px;
        margin-bottom: 16px;
      }
      .search-field {
        flex: 1;
      }
      .bundles-table {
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
      .no-data-message {
        text-align: center;
        padding: 40px;
        color: #666;
        font-size: 16px;
      }
      .discount-text {
        color: #4caf50;
        font-size: 0.9em;
        margin-left: 8px;
      }
    `,
  ],
})
export class BundlesComponent implements OnInit, OnDestroy {
  bundles: BundleDto[] = [];
  displayedColumns: string[] = ['id', 'name', 'bundlePrice', 'stockSet', 'active', 'actions'];
  totalCount = 0;
  pageSize = 10;
  pageIndex = 0;
  searchTerm = '';
  loading = false;
  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private bundleService: BundleService,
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
        this.loadBundles();
      });

    this.loadBundles();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadBundles() {
    this.loading = true;
    this.bundleService.getBundles(this.searchTerm, this.pageIndex + 1, this.pageSize).subscribe({
      next: (result: PagedResult<BundleDto>) => {
        this.bundles = result.data;
        this.totalCount = result.totalCount;
        this.loading = false;
      },
      error: (err) => {
        this.snackBar.open('Error loading bundles', 'Close', { duration: 3000 });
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
    this.loadBundles();
  }

  openCreateDialog() {
    const dialogRef = this.dialog.open(BundleDialogComponent, {
      width: '600px',
      data: { bundle: null },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadBundles();
      }
    });
  }

  openEditDialog(bundle: BundleDto) {
    const dialogRef = this.dialog.open(BundleDialogComponent, {
      width: '600px',
      data: { bundle },
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (result) {
        this.loadBundles();
      }
    });
  }

  deleteBundle(id: number) {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      data: {
        title: 'Delete Bundle',
        message: 'Are you sure you want to delete this bundle?',
      },
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (confirmed) {
        this.bundleService.deleteBundle(id).subscribe({
          next: () => {
            this.snackBar.open('Bundle deleted successfully', 'Close', { duration: 3000 });
            this.loadBundles();
          },
          error: (err) => {
            this.snackBar.open('Error deleting bundle', 'Close', { duration: 3000 });
          },
        });
      }
    });
  }
}
