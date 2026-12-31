import { HttpErrorResponse } from '@angular/common/http';

/** The explanation the API sent along (RFC 9457 `detail`), or a message that fits the kind of failure. */
export function toErrorMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }
  if (typeof error.error?.detail === 'string') {
    return error.error.detail;
  }
  if (error.status === 429) {
    return 'Too many attempts. Please wait a minute and try again.';
  }
  if (error.status === 0 || error.status >= 500) {
    return 'The server is starting up or temporarily unavailable. Please try again in a moment.';
  }
  return fallback;
}
