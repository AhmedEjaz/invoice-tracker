import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Client, SaveClient } from './client';

@Injectable({ providedIn: 'root' })
export class ClientService {
  private readonly http = inject(HttpClient);

  list() {
    return this.http.get<Client[]>('/api/clients');
  }

  /** Updates the client when there is an id, and creates one when there isn't. */
  save(id: number | null, client: SaveClient) {
    return id === null
      ? this.http.post<Client>('/api/clients', client)
      : this.http.put<Client>(`/api/clients/${id}`, client);
  }

  delete(id: number) {
    return this.http.delete<void>(`/api/clients/${id}`);
  }
}
