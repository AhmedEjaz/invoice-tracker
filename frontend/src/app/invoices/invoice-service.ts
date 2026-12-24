import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Invoice, InvoiceListItem, InvoiceStatus, InvoiceSummary, SaveInvoice } from './invoice';

@Injectable({ providedIn: 'root' })
export class InvoiceService {
  private readonly http = inject(HttpClient);

  list(status: InvoiceStatus | null) {
    return this.http.get<InvoiceListItem[]>('/api/invoices', { params: status ? { status } : {} });
  }

  summary() {
    return this.http.get<InvoiceSummary>('/api/invoices/summary');
  }

  get(id: number) {
    return this.http.get<Invoice>(`/api/invoices/${id}`);
  }

  /** Updates the invoice when there is an id, and creates one when there isn't. */
  save(id: number | null, invoice: SaveInvoice) {
    return id === null
      ? this.http.post<Invoice>('/api/invoices', invoice)
      : this.http.put<Invoice>(`/api/invoices/${id}`, invoice);
  }

  send(id: number) {
    return this.http.post<Invoice>(`/api/invoices/${id}/send`, null);
  }

  markPaid(id: number) {
    return this.http.post<Invoice>(`/api/invoices/${id}/pay`, null);
  }

  delete(id: number) {
    return this.http.delete<void>(`/api/invoices/${id}`);
  }
}
