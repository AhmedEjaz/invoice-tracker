export type InvoiceStatus = 'Draft' | 'Sent' | 'Overdue' | 'Paid';

export interface InvoiceListItem {
  id: number;
  number: string | null;
  clientName: string;
  issueDate: string;
  dueDate: string;
  status: InvoiceStatus;
  total: number;
}

export interface InvoiceSummary {
  outstanding: number;
  overdue: number;
  paidThisYear: number;
  drafts: number;
}

export interface SaveInvoiceLine {
  description: string;
  quantity: number;
  unitPrice: number;
}

export interface SaveInvoice {
  clientId: number;
  issueDate: string;
  dueDate: string;
  taxRate: number;
  lines: SaveInvoiceLine[];
}

export interface Invoice extends InvoiceListItem {
  clientId: number;
  clientEmail: string;
  clientTaxNumber: string | null;
  paidOn: string | null;
  taxRate: number;
  subtotal: number;
  tax: number;
  lines: (SaveInvoiceLine & { total: number })[];
}
