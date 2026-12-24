import { Component, computed, input } from '@angular/core';
import { InvoiceStatus } from './invoice';

const COLOURS: Record<InvoiceStatus, string> = {
  Draft: 'bg-slate-100 text-slate-700',
  Sent: 'bg-blue-100 text-blue-800',
  Overdue: 'bg-red-100 text-red-800',
  Paid: 'bg-green-100 text-green-800',
};

@Component({
  selector: 'app-status-badge',
  template: `<span class="rounded-full px-2.5 py-1 text-xs font-medium" [class]="colour()">{{
    status()
  }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<InvoiceStatus>();
  protected readonly colour = computed(() => COLOURS[this.status()]);
}
