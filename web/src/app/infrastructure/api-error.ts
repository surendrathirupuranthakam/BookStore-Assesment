import { HttpErrorResponse } from '@angular/common/http';

export function toError(err: unknown): Error {
  if (err instanceof HttpErrorResponse) {
    const detail = err.error?.detail ?? err.error?.title;
    return new Error(detail ?? `Request failed with status ${err.status}`);
  }
  return err instanceof Error ? err : new Error('Unexpected error');
}