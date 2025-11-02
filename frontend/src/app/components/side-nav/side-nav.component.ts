import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-side-nav',
  standalone: true,
  imports: [MatListModule, MatIconModule, RouterModule],
  template: `
    <mat-nav-list>
      <a mat-list-item routerLink="/products" routerLinkActive="active">
        <mat-icon>inventory_2</mat-icon>
        <span class="nav-label">Products</span>
      </a>
      <a mat-list-item routerLink="/variants" routerLinkActive="active">
        <mat-icon>category</mat-icon>
        <span class="nav-label">Variants</span>
      </a>
      <a mat-list-item routerLink="/bundles" routerLinkActive="active">
        <mat-icon>shopping_basket</mat-icon>
        <span class="nav-label">Bundles</span>
      </a>
    </mat-nav-list>
  `,
  styles: [`
    mat-nav-list {
      padding-top: 16px;
    }
    a[mat-list-item] {
      display: flex;
      align-items: center;
      gap: 16px;
    }
    .nav-label {
      margin-left: 8px;
    }
    .active {
      background-color: rgba(63, 81, 181, 0.1);
    }
  `]
})
export class SideNavComponent {
}

