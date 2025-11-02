import { Component, Input, ViewChild, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatSortModule, MatSort } from '@angular/material/sort';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-data-table',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <div class="table-container">
      <mat-form-field class="filter-field">
        <mat-label>Filter</mat-label>
        <input matInput (keyup)="applyFilter($event)" placeholder="Search" #input>
        <mat-icon matSuffix>search</mat-icon>
      </mat-form-field>
      
      <div class="table-wrapper">
        <table mat-table [dataSource]="dataSource" matSort class="mat-elevation-z8">
          <ng-container *ngFor="let col of displayedColumns" [matColumnDef]="col">
            <th mat-header-cell *matHeaderCellDef mat-sort-header>{{ getColumnHeader(col) }}</th>
            <td mat-cell *matCellDef="let row">
              <ng-content [select]="'[data-column=' + col + ']'" [ngTemplateOutlet]="templateRef" [ngTemplateOutletContext]="{ $implicit: row, col: col }"></ng-content>
              <ng-container *ngIf="!templateRef">{{ getCellValue(row, col) }}</ng-container>
            </td>
          </ng-container>

          <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
          <tr mat-row *matRowDef="let row; columns: displayedColumns"></tr>
        </table>
      </div>

      <mat-paginator
        [pageSizeOptions]="[5, 10, 20, 50]"
        showFirstLastButtons
        [pageSize]="pageSize"
        [length]="totalCount"
        (page)="onPageChange($event)">
      </mat-paginator>
    </div>
  `,
  styles: [`
    .table-container {
      width: 100%;
    }
    .filter-field {
      width: 100%;
      margin-bottom: 16px;
    }
    .table-wrapper {
      overflow: auto;
      max-height: 600px;
    }
    table {
      width: 100%;
    }
    th {
      font-weight: 600;
    }
    .mat-column-actions {
      width: 150px;
    }
  `]
})
export class DataTableComponent<T> {
  @Input() data: T[] = [];
  @Input() displayedColumns: string[] = [];
  @Input() totalCount: number = 0;
  @Input() pageSize: number = 10;
  @Input() pageIndex: number = 0;
  @Output() pageChange = new EventEmitter<any>();

  dataSource = new MatTableDataSource<T>();
  templateRef: any;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit() {
    this.dataSource.data = this.data;
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  ngOnChanges() {
    this.dataSource.data = this.data;
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

  onPageChange(event: any) {
    this.pageChange.emit(event);
  }

  getColumnHeader(col: string): string {
    return col.charAt(0).toUpperCase() + col.slice(1).replace(/([A-Z])/g, ' $1');
  }

  getCellValue(row: any, col: string): string {
    return row[col]?.toString() || '';
  }
}

