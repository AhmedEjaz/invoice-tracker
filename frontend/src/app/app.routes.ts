import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'invoices' },
  {
    path: 'invoices',
    title: 'Invoices',
    loadComponent: () => import('./invoices/invoice-list').then((m) => m.InvoiceList),
  },
  {
    path: 'invoices/new',
    title: 'New invoice',
    loadComponent: () => import('./invoices/invoice-form').then((m) => m.InvoiceForm),
  },
  {
    path: 'invoices/:id',
    title: 'Invoice',
    loadComponent: () => import('./invoices/invoice-detail').then((m) => m.InvoiceDetail),
  },
  {
    path: 'invoices/:id/edit',
    title: 'Edit invoice',
    loadComponent: () => import('./invoices/invoice-form').then((m) => m.InvoiceForm),
  },
  {
    path: 'clients',
    title: 'Clients',
    loadComponent: () => import('./clients/client-list').then((m) => m.ClientList),
  },
  { path: '**', redirectTo: 'invoices' },
];
