import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/products',
    pathMatch: 'full'
  },
  {
    path: 'products',
    loadComponent: () => import('./pages/products/products.component').then(m => m.ProductsComponent)
  },
  {
    path: 'variants',
    loadComponent: () => import('./pages/variants/variants.component').then(m => m.VariantsComponent)
  },
  {
    path: 'bundles',
    loadComponent: () => import('./pages/bundles/bundles.component').then(m => m.BundlesComponent)
  }
];

