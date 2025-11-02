import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { BundleService } from '../../services/bundle.service';
import { VariantService } from '../../services/variant.service';
import { BundleDto, ReserveBundleRequest } from '../../models/bundle.models';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { forkJoin, of } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

@Component({
  selector: 'app-reserve-bundle-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSnackBarModule,
  ],
  template: `
    <h2 mat-dialog-title>Reserve Bundle - {{ data.bundle.name }}</h2>
    <mat-dialog-content>
      <form [formGroup]="reserveForm">
        <mat-form-field class="full-width">
          <mat-label>Quantity</mat-label>
          <input matInput type="number" formControlName="qty" required min="1" />
          <mat-error *ngIf="reserveForm.get('qty')?.hasError('required')"
            >Quantity is required</mat-error
          >
          <mat-error *ngIf="reserveForm.get('qty')?.hasError('min')"
            >Quantity must be at least 1</mat-error
          >
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button
        mat-raised-button
        color="primary"
        (click)="onReserve()"
        [disabled]="!reserveForm.valid"
      >
        Reserve
      </button>
    </mat-dialog-actions>
  `,
  styles: [
    `
      .full-width {
        width: 100%;
        margin-bottom: 16px;
      }
    `,
  ],
})
export class ReserveBundleDialogComponent {
  reserveForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private bundleService: BundleService,
    private variantService: VariantService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<ReserveBundleDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { bundle: BundleDto }
  ) {
    this.reserveForm = this.fb.group({
      qty: [1, [Validators.required, Validators.min(1)]],
    });
  }

  onCancel() {
    this.dialogRef.close();
  }

  onReserve() {
    if (this.reserveForm.valid) {
      const request: ReserveBundleRequest = this.reserveForm.value;

      // Check for zero-stock variants before reserving
      if (this.data.bundle.items && this.data.bundle.items.length > 0) {
        // All items are variants now (no more MASTER type)
        const variantItems = this.data.bundle.items;

        // Check each variant's stock
        const variantChecks = variantItems.map((item) =>
          this.variantService.getVariantById(item.variantId).pipe(catchError(() => of(null)))
        );

        forkJoin(variantChecks).subscribe({
          next: (variants) => {
            const zeroStockVariants = variants.filter((v) => v && v.stockQty === 0);

            if (zeroStockVariants.length > 0) {
              this.snackBar.open('Cannot reserve: at least one component is sold out.', 'Close', {
                duration: 5000,
                panelClass: ['warning-snackbar'],
              });
              return;
            }

            // Proceed with reservation if no zero-stock variants
            this.performReservation(request);
          },
          error: () => {
            // If variant check fails, still try to reserve (backend will validate)
            this.performReservation(request);
          },
        });
      } else {
        // No items, proceed with reservation
        this.performReservation(request);
      }
    }
  }

  private performReservation(request: ReserveBundleRequest) {
    this.bundleService.reserveBundle(this.data.bundle.id, request).subscribe({
      next: () => {
        this.snackBar.open('Bundle reserved successfully', 'Close', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.snackBar.open(
          'Error reserving bundle: ' + (err.error?.detail || err.message),
          'Close',
          { duration: 5000 }
        );
      },
    });
  }
}
