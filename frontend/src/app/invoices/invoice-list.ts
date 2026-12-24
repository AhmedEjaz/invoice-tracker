import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { errorMessage } from '../shared/error-message';
import { InvoiceListItem, InvoiceStatus, InvoiceSummary } from './invoice';
import { InvoiceService } from './invoice-service';
import { StatusBadge } from './status-badge';

@Component({
  selector: 'app-invoice-list',
  imports: [CurrencyPipe, DatePipe, RouterLink, StatusBadge],
  templateUrl: './invoice-list.html',
})
export class InvoiceList {
  private readonly invoiceService = inject(InvoiceService);

  protected readonly filters: { label: string; status: InvoiceStatus | null }[] = [
    { label: 'All', status: null },
    { label: 'Drafts', status: 'Draft' },
    { label: 'Sent', status: 'Sent' },
    { label: 'Overdue', status: 'Overdue' },
    { label: 'Paid', status: 'Paid' },
  ];

  protected readonly selected = signal<InvoiceStatus | null>(null);
  protected readonly invoices = signal<InvoiceListItem[] | null>(null);
  protected readonly summary = signal<InvoiceSummary | null>(null);
  protected readonly error = signal('');

  constructor() {
    this.show(null);
    this.invoiceService.summary().subscribe({
      next: (summary) => this.summary.set(summary),
      error: (error) => this.error.set(errorMessage(error)),
    });
  }

  protected show(status: InvoiceStatus | null) {
    this.selected.set(status);
    this.invoiceService.list(status).subscribe({
      next: (invoices) => {
        // Ignore a slow answer for a filter that is no longer selected.
        if (this.selected() === status) this.invoices.set(invoices);
      },
      error: (error) => this.error.set(errorMessage(error)),
    });
  }
}
