export interface SaveClient {
  name: string;
  email: string;
  taxNumber: string | null;
}

export interface Client extends SaveClient {
  id: number;
}
