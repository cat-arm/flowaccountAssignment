import { Component, Inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
  AbstractControl,
  ValidationErrors,
} from '@angular/forms';
import { MatDialogModule, MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { BundleService } from '../../services/bundle.service';
import { ProductService } from '../../services/product.service';
import { VariantService } from '../../services/variant.service';
import {
  BundleDto,
  CreateBundleRequest,
  UpdateBundleRequest,
  CreateBundleItemRequest,
} from '../../models/bundle.models';
import { ProductDto, ProductVariantDto } from '../../models/product.models';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { Observable, forkJoin } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-bundle-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatCheckboxModule,
    MatIconModule,
    MatSnackBarModule,
  ],
  template: `
    <h2 mat-dialog-title>{{ data.bundle ? 'Edit Bundle' : 'Create Bundle' }}</h2>
    <mat-dialog-content>
      <form [formGroup]="bundleForm">
        <mat-form-field class="full-width">
          <mat-label>Name</mat-label>
          <input matInput formControlName="name" required />
          <mat-error *ngIf="bundleForm.get('name')?.hasError('required')"
            >Name is required</mat-error
          >
        </mat-form-field>

        <mat-checkbox formControlName="active">Active</mat-checkbox>

        <h3>Items</h3>
        <div formArrayName="items">
          <div
            *ngFor="let itemGroup of itemsArray.controls; let i = index"
            [formGroup]="$any(itemGroup)"
            class="item-row"
          >
            <mat-form-field>
              <mat-label>Product</mat-label>
              <mat-select
                formControlName="productId"
                required
                (selectionChange)="onProductChange(i, $event.value)"
              >
                <mat-option *ngFor="let product of products" [value]="product.id">
                  {{ product.name }}
                </mat-option>
              </mat-select>
              <mat-error *ngIf="itemGroup.get('productId')?.hasError('required')"
                >Product is required</mat-error
              >
            </mat-form-field>
            <mat-form-field>
              <mat-label>Variant</mat-label>
              <mat-select
                formControlName="variantId"
                required
                (selectionChange)="onVariantChange(i, $event.value)"
              >
                <mat-option *ngFor="let variant of getVariantsForProduct(i)" [value]="variant.id">
                  {{ variant.sku }}
                </mat-option>
              </mat-select>
              <mat-error *ngIf="itemGroup.get('variantId')?.hasError('required')"
                >Variant is required</mat-error
              >
              <mat-hint *ngIf="getSelectedVariantPrice(i)">
                Price per unit: {{ getSelectedVariantPrice(i) | currency }}
              </mat-hint>
            </mat-form-field>
            <mat-form-field>
              <mat-label>Quantity</mat-label>
              <input matInput type="number" formControlName="qty" required min="1" />
              <mat-hint *ngIf="getMaxQuantity(i) !== undefined"
                >Max: {{ getMaxQuantity(i) }}</mat-hint
              >
              <mat-error *ngIf="itemGroup.get('qty')?.hasError('required')"
                >Quantity is required</mat-error
              >
              <mat-error *ngIf="itemGroup.get('qty')?.hasError('maxQuantity')"
                >Quantity exceeds available stock</mat-error
              >
            </mat-form-field>
            <button
              mat-icon-button
              (click)="removeItem(i)"
              *ngIf="itemsArray.length > 1"
              type="button"
            >
              <mat-icon>delete</mat-icon>
            </button>
          </div>
        </div>
        <button mat-raised-button type="button" (click)="addItem()">
          <mat-icon>add</mat-icon>
          Add Item
        </button>

        <h3>Bundle Configuration</h3>
        <mat-form-field class="full-width">
          <mat-label>Bundle Set Quantity</mat-label>
          <input matInput type="number" formControlName="bundleSetQuantity" required min="1" />
          <mat-hint>Number of bundle sets</mat-hint>
          <mat-error *ngIf="bundleForm.get('bundleSetQuantity')?.hasError('required')"
            >Bundle Set Quantity is required</mat-error
          >
          <mat-error *ngIf="bundleForm.get('bundleSetQuantity')?.hasError('maxQuantity')"
            >Total quantity exceeds available stock</mat-error
          >
        </mat-form-field>

        <mat-form-field class="full-width">
          <mat-label>Discount Type</mat-label>
          <mat-select formControlName="discountType">
            <mat-option value="">None</mat-option>
            <mat-option value="PERCENT">Percent (%)</mat-option>
            <mat-option value="CONSTANT">Constant Amount ($)</mat-option>
          </mat-select>
        </mat-form-field>

        <mat-form-field class="full-width" *ngIf="getDiscountType()">
          <mat-label>{{
            getDiscountType() === 'PERCENT' ? 'Discount Percent' : 'Discount Amount'
          }}</mat-label>
          <input
            matInput
            type="number"
            formControlName="discountValue"
            [min]="0"
            [max]="getDiscountType() === 'PERCENT' ? 100 : null"
            step="0.01"
          />
          <mat-hint *ngIf="getDiscountType() === 'PERCENT'">Discount percentage (0-100)</mat-hint>
          <mat-hint *ngIf="getDiscountType() === 'CONSTANT'">Discount amount in currency</mat-hint>
        </mat-form-field>

        <div class="price-summary">
          <h4>Price Summary</h4>
          <p><strong>Total Price (before discount):</strong> {{ getTotalPrice() | currency }}</p>
          <p *ngIf="getDiscountAmount() > 0">
            <strong>Discount:</strong> {{ getDiscountDisplayText() }}
          </p>
          <p *ngIf="getDiscountAmount() > 0">
            <strong>Price After Discount:</strong> {{ getPriceAfterDiscount() | currency }}
          </p>
        </div>
      </form>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <button mat-button (click)="onCancel()">Cancel</button>
      <button
        mat-raised-button
        color="primary"
        (click)="onSave()"
        [disabled]="!bundleForm.valid || hasQuantityErrors()"
      >
        {{ data.bundle ? 'Update' : 'Create' }}
      </button>
    </mat-dialog-actions>
  `,
  styles: [
    `
      .full-width {
        width: 100%;
        margin-bottom: 16px;
      }
      .item-row {
        display: flex;
        gap: 16px;
        align-items: flex-start;
        margin-bottom: 16px;
        padding: 16px;
        border: 1px solid #e0e0e0;
        border-radius: 4px;
      }
      mat-form-field {
        flex: 1;
      }
      h3 {
        margin-top: 24px;
        margin-bottom: 16px;
      }
      h4 {
        margin-top: 16px;
        margin-bottom: 8px;
      }
      .price-summary {
        margin-top: 24px;
        padding: 16px;
        background-color: #f5f5f5;
        border-radius: 4px;
      }
      .price-summary p {
        margin: 8px 0;
      }
    `,
  ],
})
export class BundleDialogComponent implements OnInit {
  bundleForm: FormGroup;
  itemsArray: FormArray;
  products: ProductDto[] = [];
  allVariants: ProductVariantDto[] = [];
  productVariantsMap: Map<number, ProductVariantDto[]> = new Map();

  constructor(
    private fb: FormBuilder,
    private bundleService: BundleService,
    private productService: ProductService,
    private variantService: VariantService,
    private snackBar: MatSnackBar,
    private cdr: ChangeDetectorRef,
    public dialogRef: MatDialogRef<BundleDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { bundle: BundleDto | null }
  ) {
    this.itemsArray = this.fb.array([]);
    this.bundleForm = this.fb.group({
      name: ['', Validators.required],
      bundleSetQuantity: [1, [Validators.required, Validators.min(1)]],
      discountType: [''],
      discountValue: [0, [Validators.min(0)]],
      active: [true],
      items: this.itemsArray,
    });

    // Watch bundleSetQuantity changes to re-validate item quantities
    this.bundleForm.get('bundleSetQuantity')?.valueChanges.subscribe(() => {
      this.itemsArray.controls.forEach((itemGroup) => {
        itemGroup.get('qty')?.updateValueAndValidity();
      });
      // Trigger change detection to update Max display
      this.cdr.markForCheck();
    });

    // Watch item quantity changes to update Max display
    this.itemsArray.controls.forEach((itemGroup) => {
      itemGroup.get('qty')?.valueChanges.subscribe(() => {
        // Trigger change detection to update Max display
        this.cdr.markForCheck();
      });
    });
  }

  ngOnInit() {
    // Load products and variants
    forkJoin({
      products: this.productService.getProducts(undefined, undefined, undefined, 1, 1000),
      variants: this.variantService.getVariants(undefined, undefined, undefined, 1, 1000),
    }).subscribe({
      next: (result) => {
        this.products = result.products.data;
        this.allVariants = result.variants.data;

        // Build product variants map
        this.products.forEach((product) => {
          if (product.productVariants) {
            this.productVariantsMap.set(product.id, product.productVariants);
          }
        });

        if (this.data.bundle) {
          this.loadBundleData();
        } else {
          this.addItem();
        }
      },
      error: (err) => {
        this.snackBar.open('Error loading products/variants', 'Close', { duration: 3000 });
      },
    });
  }

  loadBundleData() {
    const bundle = this.data.bundle!;
    this.bundleForm.patchValue({
      name: bundle.name,
      bundleSetQuantity: bundle.bundleSetQuantity || 1,
      discountType: bundle.discountType || '',
      discountValue: bundle.discountValue || 0,
      active: bundle.active,
    });

    if (bundle.items) {
      bundle.items.forEach((item) => {
        // Find the variant to get product
        const variant = this.allVariants.find((v) => v.id === item.variantId);
        if (variant) {
          // Find product that contains this variant
          const product = this.products.find((p) =>
            p.productVariants?.some((v) => v.id === variant.id)
          );
          if (product) {
            const itemGroup = this.fb.group({
              productId: [product.id, Validators.required],
              variantId: [item.variantId, Validators.required],
              qty: [
                item.qty,
                [Validators.required, Validators.min(1), this.maxQuantityValidator.bind(this)],
              ],
            });
            this.itemsArray.push(itemGroup);
            // Watch quantity changes for this item
            itemGroup.get('qty')?.valueChanges.subscribe(() => {
              this.cdr.markForCheck();
            });
          }
        }
      });
    }
  }

  addItem() {
    const itemGroup = this.fb.group({
      productId: [null, Validators.required],
      variantId: [null, Validators.required],
      qty: [1, [Validators.required, Validators.min(1), this.maxQuantityValidator.bind(this)]],
    });
    this.itemsArray.push(itemGroup);
    // Watch quantity changes for this new item
    itemGroup.get('qty')?.valueChanges.subscribe(() => {
      this.cdr.markForCheck();
    });
  }

  removeItem(index: number) {
    this.itemsArray.removeAt(index);
    this.bundleForm.updateValueAndValidity();
  }

  onProductChange(itemIndex: number, productId: number) {
    const itemGroup = this.itemsArray.at(itemIndex);
    itemGroup.patchValue({ variantId: null });
    itemGroup.get('variantId')?.updateValueAndValidity();
    itemGroup.get('qty')?.updateValueAndValidity();
  }

  onVariantChange(itemIndex: number, variantId: number) {
    const itemGroup = this.itemsArray.at(itemIndex);
    itemGroup.get('qty')?.updateValueAndValidity();
  }

  getVariantsForProduct(itemIndex: number): ProductVariantDto[] {
    const itemGroup = this.itemsArray.at(itemIndex);
    const productId = itemGroup.get('productId')?.value;
    if (!productId) {
      return [];
    }
    return this.productVariantsMap.get(productId) || [];
  }

  getSelectedVariantPrice(itemIndex: number): number | null {
    const itemGroup = this.itemsArray.at(itemIndex);
    const variantId = itemGroup.get('variantId')?.value;
    if (!variantId) {
      return null;
    }
    const variant = this.allVariants.find((v) => v.id === variantId);
    return variant ? variant.price : null;
  }

  getMaxQuantity(itemIndex: number): number | undefined {
    const itemGroup = this.itemsArray.at(itemIndex);
    const variantId = itemGroup.get('variantId')?.value;
    if (!variantId) {
      return undefined;
    }
    const variant = this.allVariants.find((v) => v.id === variantId);
    if (!variant) {
      return undefined;
    }
    const bundleSetQuantity = this.bundleForm.get('bundleSetQuantity')?.value || 1;
    const currentQty = itemGroup.get('qty')?.value || 0;

    // Calculate remaining stock after subtracting quantity used by this item
    // If currentQty = 2, bundleSetQuantity = 2, then totalUsed = 2 * 2 = 4
    // Remaining stock = 10 - 4 = 6
    // Max qty per bundle set that can be added = floor(remaining / bundleSetQuantity) = floor(6 / 2) = 3
    // But user wants to see total remaining stock, so Max = 6

    // Calculate how much stock is already used by this item
    const totalUsedByThisItem = currentQty * bundleSetQuantity;
    const remainingStock = variant.stockQty - totalUsedByThisItem;

    // Max = remaining stock (the user wants to see how much is left)
    // But we need to make sure it's not negative
    return Math.max(0, remainingStock);
  }

  maxQuantityValidator(control: AbstractControl): ValidationErrors | null {
    const itemGroup = control.parent;
    if (!itemGroup) {
      return null;
    }

    const variantId = itemGroup.get('variantId')?.value;
    const qty = control.value;
    const bundleSetQuantity = this.bundleForm.get('bundleSetQuantity')?.value || 1;

    if (!variantId || !qty) {
      return null;
    }

    const variant = this.allVariants.find((v) => v.id === variantId);
    if (!variant) {
      return null;
    }

    const totalQtyNeeded = qty * bundleSetQuantity;
    if (variant.stockQty < totalQtyNeeded) {
      return { maxQuantity: true };
    }

    return null;
  }

  getTotalPrice(): number {
    let total = 0;
    this.itemsArray.controls.forEach((itemGroup) => {
      const qty = itemGroup.get('qty')?.value || 0;
      const variantId = itemGroup.get('variantId')?.value;
      if (variantId) {
        const variant = this.allVariants.find((v) => v.id === variantId);
        if (variant) {
          total += variant.price * qty;
        }
      }
    });
    return total;
  }

  getDiscountType(): string {
    return this.bundleForm.get('discountType')?.value || '';
  }

  getDiscountValue(): number {
    return this.bundleForm.get('discountValue')?.value || 0;
  }

  getDiscountAmount(): number {
    const totalPrice = this.getTotalPrice();
    const discountType = this.getDiscountType();
    const discountValue = this.getDiscountValue();

    if (!discountType || discountValue <= 0) {
      return 0;
    }

    if (discountType === 'PERCENT') {
      return totalPrice * (discountValue / 100);
    } else if (discountType === 'CONSTANT') {
      return Math.min(discountValue, totalPrice); // Don't exceed total price
    }

    return 0;
  }

  getDiscountDisplayText(): string {
    const discountType = this.getDiscountType();
    const discountValue = this.getDiscountValue();
    const discountAmount = this.getDiscountAmount();

    if (discountType === 'PERCENT') {
      return `${discountValue}% ($${discountAmount.toFixed(2)})`;
    } else if (discountType === 'CONSTANT') {
      return `$${discountValue} ($${discountAmount.toFixed(2)})`;
    }

    return '';
  }

  getPriceAfterDiscount(): number {
    const totalPrice = this.getTotalPrice();
    const discountAmount = this.getDiscountAmount();
    return totalPrice - discountAmount;
  }

  hasQuantityErrors(): boolean {
    for (let i = 0; i < this.itemsArray.length; i++) {
      const itemGroup = this.itemsArray.at(i);
      if (itemGroup.get('qty')?.hasError('maxQuantity')) {
        return true;
      }
    }
    return this.bundleForm.get('bundleSetQuantity')?.hasError('maxQuantity') || false;
  }

  onCancel() {
    this.dialogRef.close();
  }

  onSave() {
    if (this.bundleForm.valid && !this.hasQuantityErrors()) {
      const formValue = this.bundleForm.value;
      const items: CreateBundleItemRequest[] = this.itemsArray.value.map((item: any) => {
        const variant = this.allVariants.find((v) => v.id === item.variantId);
        return {
          variantId: item.variantId,
          qty: item.qty,
          price: variant?.price || 0,
        };
      });

      if (this.data.bundle) {
        const request: UpdateBundleRequest = {
          name: formValue.name,
          bundleSetQuantity: formValue.bundleSetQuantity,
          discountType: formValue.discountType || undefined,
          discountValue:
            formValue.discountValue && formValue.discountValue > 0
              ? formValue.discountValue
              : undefined,
          active: formValue.active,
          items,
        };
        this.bundleService.updateBundle(this.data.bundle.id, request).subscribe({
          next: () => {
            this.snackBar.open('Bundle updated successfully', 'Close', { duration: 3000 });
            this.dialogRef.close(true);
          },
          error: (err) => {
            this.snackBar.open(
              'Error updating bundle: ' + (err.error?.detail || err.message),
              'Close',
              { duration: 5000 }
            );
          },
        });
      } else {
        const request: CreateBundleRequest = {
          name: formValue.name,
          bundleSetQuantity: formValue.bundleSetQuantity,
          discountType: formValue.discountType || undefined,
          discountValue:
            formValue.discountValue && formValue.discountValue > 0
              ? formValue.discountValue
              : undefined,
          active: formValue.active,
          items,
        };
        this.bundleService.createBundle(request).subscribe({
          next: () => {
            this.snackBar.open('Bundle created successfully', 'Close', { duration: 3000 });
            this.dialogRef.close(true);
          },
          error: (err) => {
            this.snackBar.open(
              'Error creating bundle: ' + (err.error?.detail || err.message),
              'Close',
              { duration: 5000 }
            );
          },
        });
      }
    }
  }
}
