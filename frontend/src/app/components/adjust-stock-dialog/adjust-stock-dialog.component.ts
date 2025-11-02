import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { VariantService } from '../../services/variant.service';
import { ProductVariantDto, AdjustStockRequest } from '../../models/product.models';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-adjust-stock-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSnackBarModule
  ],
  template: `
    <h2 mat-dialog-title>Adjust Stock - {{ data.variant.sku }}</h2>
    <mat-dialog-content>
      <p>Current Stock: <strong>{{ data.variant.stockQty }}</strong></p>
      <form [formGroup]="adjustForm">
        <mat-form-field class="full-width">
          <mat-label>Delta (positive to add, negative to subtract)</mat-label>
          <input matInput type="number" formControlName="delta" required>
          <mat-error *ngIf="adjustForm.get('delta')?.hasError('required')">Delta is required</mat-error>
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Reason</mat-label>
          <input matInput formControlName="reason" required>
          <mat-error *ngIf="adjustForm.get('reason')?.hasError('required')">Reason is required</mat-error>
        </mat-form-field>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onSave()" [disabled]="!adjustForm.valid">
        Adjust
      </button>
    </mat-dialog-actions>
  `,
  styles: [`
    .full-width {
      width: 100%;
      margin-bottom: 16px;
    }
    mat-dialog-content p {
      margin-bottom: 16px;
    }
  `]
})
export class AdjustStockDialogComponent {
  adjustForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private variantService: VariantService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<AdjustStockDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { variant: ProductVariantDto }
  ) {
    this.adjustForm = this.fb.group({
      delta: [0, Validators.required],
      reason: ['', Validators.required]
    });
  }

  onCancel() {
    this.dialogRef.close();
  }

  onSave() {
    if (this.adjustForm.valid) {
      const request: AdjustStockRequest = this.adjustForm.value;
      this.variantService.adjustStock(this.data.variant.id, request).subscribe({
        next: () => {
          this.snackBar.open('Stock adjusted successfully', 'Close', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.snackBar.open('Error adjusting stock: ' + (err.error?.detail || err.message), 'Close', { duration: 5000 });
        }
      });
    }
  }
}

