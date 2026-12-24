import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { errorMessage } from '../shared/error-message';
import { Client } from './client';
import { ClientService } from './client-service';

@Component({
  selector: 'app-client-list',
  imports: [ReactiveFormsModule],
  templateUrl: './client-list.html',
})
export class ClientList {
  private readonly clientService = inject(ClientService);

  protected readonly clients = signal<Client[]>([]);
  protected readonly editingId = signal<number | null>(null);
  protected readonly error = signal('');

  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    taxNumber: ['', Validators.maxLength(30)],
  });

  constructor() {
    this.load();
  }

  protected edit(client: Client) {
    this.error.set('');
    this.editingId.set(client.id);
    this.form.setValue({
      name: client.name,
      email: client.email,
      taxNumber: client.taxNumber ?? '',
    });
  }

  protected clearForm() {
    this.editingId.set(null);
    this.form.reset();
  }

  protected save() {
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    const { name, email, taxNumber } = this.form.getRawValue();
    this.clientService
      .save(this.editingId(), { name, email, taxNumber: taxNumber || null })
      .subscribe({
        next: () => {
          this.clearForm();
          this.load();
        },
        error: (error) => this.error.set(errorMessage(error)),
      });
  }

  protected delete(client: Client) {
    if (!confirm(`Delete ${client.name}?`)) return;

    this.clientService.delete(client.id).subscribe({
      next: () => {
        if (this.editingId() === client.id) this.clearForm();
        this.load();
      },
      error: (error) => this.error.set(errorMessage(error)),
    });
  }

  private load() {
    this.clientService.list().subscribe({
      next: (clients) => {
        this.clients.set(clients);
        this.error.set('');
      },
      error: (error) => this.error.set(errorMessage(error)),
    });
  }
}
