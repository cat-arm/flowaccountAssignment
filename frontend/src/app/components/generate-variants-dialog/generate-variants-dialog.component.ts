import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ProductService } from '../../services/product.service';
import {
  ProductDto,
  BulkCreateVariantsRequest,
  CreateProductVariantRequest,
} from '../../models/product.models';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-generate-variants-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatTableModule,
    MatIconModule,
    MatCheckboxModule,
    MatSnackBarModule,
  ],
  template: `
    <h2 mat-dialog-title>Generate Variants for {{ data.product.name }}</h2>
    <mat-dialog-content>
      <div class="variant-form">
        <div
          *ngFor="let variantGroup of variantsArray.controls; let i = index"
          [formGroup]="$any(variantGroup)"
          class="variant-row"
        >
          <mat-form-field>
            <mat-label>SKU</mat-label>
            <input matInput formControlName="sku" required />
          </mat-form-field>
          <mat-form-field>
            <mat-label>Price</mat-label>
            <input matInput type="number" formControlName="price" required min="0" />
          </mat-form-field>
          <mat-form-field>
            <mat-label>Stock Qty</mat-label>
            <input matInput type="number" formControlName="stockQty" required min="0" />
          </mat-form-field>
          <button mat-icon-button (click)="removeVariant(i)" *ngIf="variantsArray.length > 1">
            <mat-icon>delete</mat-icon>
          </button>
        </div>
        <button mat-raised-button (click)="addVariant()">
          <mat-icon>add</mat-icon>
          Add Variant
        </button>
      </div>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button mat-raised-button color="primary" (click)="onSave()" [disabled]="!variantsForm.valid">
        Generate Variants
      </button>
    </mat-dialog-actions>
  `,
  styles: [
    `
      .variant-form {
        min-height: 300px;
      }
      .variant-row {
        display: flex;
        gap: 16px;
        align-items: center;
        margin-bottom: 16px;
      }
      mat-form-field {
        flex: 1;
      }
    `,
  ],
})
export class GenerateVariantsDialogComponent implements OnInit {
  variantsForm: FormGroup;
  variantsArray: FormArray;

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<GenerateVariantsDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { product: ProductDto }
  ) {
    this.variantsArray = this.fb.array([]);
    this.variantsForm = this.fb.group({
      variants: this.variantsArray,
    });
  }

  ngOnInit() {
    this.addVariant();
  }

  addVariant() {
    const variantGroup = this.fb.group({
      sku: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0)]],
      stockQty: [0, [Validators.required, Validators.min(0)]],
      optionMap: [{}],
    });
    this.variantsArray.push(variantGroup);
  }

  removeVariant(index: number) {
    this.variantsArray.removeAt(index);
  }

  onCancel() {
    this.dialogRef.close();
  }

  onSave() {
    if (this.variantsForm.valid) {
      const variants: CreateProductVariantRequest[] = this.variantsArray.value;
      const request: BulkCreateVariantsRequest = { variants };

      this.productService.bulkCreateVariants(this.data.product.id, request).subscribe({
        next: () => {
          this.snackBar.open('Variants created successfully', 'Close', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: (err) => {
          this.snackBar.open(
            'Error creating variants: ' + (err.error?.detail || err.message),
            'Close',
            { duration: 5000 }
          );
        },
      });
    }
  }
}
