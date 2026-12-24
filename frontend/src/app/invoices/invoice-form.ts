import { CurrencyPipe, formatDate } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Client } from '../clients/client';
import { ClientService } from '../clients/client-service';
import { errorMessage } from '../shared/error-message';
import { SaveInvoiceLine } from './invoice';
import { InvoiceService } from './invoice-service';

/** Used for both a new invoice and editing a draft. */
@Component({
  selector: 'app-invoice-form',
  imports: [CurrencyPipe, ReactiveFormsModule, RouterLink],
  templateUrl: './invoice-form.html',
})
export class InvoiceForm implements OnInit {
  private readonly invoiceService = inject(InvoiceService);
  private readonly clientService = inject(ClientService);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  /** Comes from the URL. It is missing for a new invoice. */
  readonly id = input<string>();
  protected readonly invoiceId = computed(() => (this.id() ? Number(this.id()) : null));

  protected readonly clients = signal<Client[]>([]);
  protected readonly error = signal('');
  protected readonly saving = signal(false);

  protected readonly form = this.fb.group({
    clientId: [0, Validators.min(1)],
    issueDate: [isoDate(0), Validators.required],
    dueDate: [isoDate(30), Validators.required],
    taxRate: [23, [Validators.required, Validators.min(0), Validators.max(100)]],
    lines: this.fb.array([this.newLine()]),
  });

  private readonly formValue = toSignal(this.form.valueChanges, { initialValue: this.form.value });

  /** A preview while typing. The API calculates the amounts that are saved. */
  protected readonly preview = computed(() => {
    const { lines = [], taxRate = 0 } = this.formValue();
    const subtotal = lines.reduce(
      (sum, line) => sum + roundToCents((line.quantity ?? 0) * (line.unitPrice ?? 0)),
      0,
    );
    const tax = roundToCents((subtotal * taxRate) / 100);
    return { subtotal, tax, total: subtotal + tax };
  });

  ngOnInit() {
    this.clientService.list().subscribe({
      next: (clients) => this.clients.set(clients),
      error: (error) => this.error.set(errorMessage(error)),
    });

    const id = this.invoiceId();
    if (id !== null) this.loadInvoice(id);
  }

  protected get lines() {
    return this.form.controls.lines;
  }

  protected addLine() {
    this.lines.push(this.newLine());
  }

  protected removeLine(index: number) {
    this.lines.removeAt(index);
  }

  protected save() {
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    this.saving.set(true);
    this.invoiceService.save(this.invoiceId(), this.form.getRawValue()).subscribe({
      next: (invoice) => this.router.navigate(['/invoices', invoice.id]),
      error: (error) => {
        this.error.set(errorMessage(error));
        this.saving.set(false);
      },
    });
  }

  private loadInvoice(id: number) {
    this.invoiceService.get(id).subscribe({
      next: (invoice) => {
        if (invoice.status !== 'Draft') {
          this.router.navigate(['/invoices', id]);
          return;
        }
        this.lines.clear();
        invoice.lines.forEach((line) => this.lines.push(this.newLine(line)));
        this.form.patchValue({
          clientId: invoice.clientId,
          issueDate: invoice.issueDate,
          dueDate: invoice.dueDate,
          taxRate: invoice.taxRate,
        });
      },
      error: (error) => this.error.set(errorMessage(error)),
    });
  }

  private newLine(line: SaveInvoiceLine = { description: '', quantity: 1, unitPrice: 0 }) {
    return this.fb.group({
      description: [line.description, [Validators.required, Validators.maxLength(200)]],
      quantity: [
        line.quantity,
        [Validators.required, Validators.min(0.01), Validators.max(100_000)],
      ],
      unitPrice: [
        line.unitPrice,
        [Validators.required, Validators.min(0), Validators.max(1_000_000)],
      ],
    });
  }
}

function isoDate(daysFromToday: number): string {
  const date = new Date();
  date.setDate(date.getDate() + daysFromToday);
  return formatDate(date, 'yyyy-MM-dd', 'en-US');
}

function roundToCents(amount: number): number {
  return Math.round(amount * 100) / 100;
}
