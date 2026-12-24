import { HttpErrorResponse } from '@angular/common/http';

/** Gets a readable message from the "problem details" format that the API uses for errors. */
export function errorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 429) {
      return 'The demo is getting a lot of changes right now. Try again in a minute.';
    }
    if (error.error?.errors) {
      return Object.values(error.error.errors as Record<string, string[]>)
        .flat()
        .join(' ');
    }
    if (error.error?.detail) {
      return error.error.detail;
    }
  }
  return 'Something went wrong. Check that the API is running, then try again.';
}
