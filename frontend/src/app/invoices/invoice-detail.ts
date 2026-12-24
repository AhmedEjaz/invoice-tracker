import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, input, numberAttribute, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { errorMessage } from '../shared/error-message';
import { Invoice } from './invoice';
import { InvoiceService } from './invoice-service';
import { StatusBadge } from './status-badge';

@Component({
  selector: 'app-invoice-detail',
  imports: [CurrencyPipe, DatePipe, RouterLink, StatusBadge],
  templateUrl: './invoice-detail.html',
})
export class InvoiceDetail implements OnInit {
  private readonly invoiceService = inject(InvoiceService);
  private readonly router = inject(Router);

  /** Comes from the URL. */
  readonly id = input.required({ transform: numberAttribute });

  protected readonly invoice = signal<Invoice | null>(null);
  protected readonly error = signal('');
  protected readonly busy = signal(false);

  ngOnInit() {
    this.run(this.invoiceService.get(this.id()));
  }

  protected send() {
    if (!confirm('Mark this invoice as sent? You can no longer edit it after that.')) return;
    this.run(this.invoiceService.send(this.id()));
  }

  protected markPaid() {
    this.run(this.invoiceService.markPaid(this.id()));
  }

  protected delete() {
    if (!confirm('Delete this draft?')) return;
    this.invoiceService.delete(this.id()).subscribe({
      next: () => this.router.navigate(['/invoices']),
      error: (error) => this.error.set(errorMessage(error)),
    });
  }

  protected print() {
    window.print();
  }

  private run(request: Observable<Invoice>) {
    this.busy.set(true);
    this.error.set('');
    request.subscribe({
      next: (invoice) => {
        this.invoice.set(invoice);
        this.busy.set(false);
      },
      error: (error) => {
        this.error.set(errorMessage(error));
        this.busy.set(false);
      },
    });
  }
}
