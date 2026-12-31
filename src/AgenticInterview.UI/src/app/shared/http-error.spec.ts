import { HttpErrorResponse } from '@angular/common/http';
import { toErrorMessage } from './http-error';

describe('toErrorMessage', () => {
  const http = (status: number, error: unknown = null) =>
    toErrorMessage(new HttpErrorResponse({ status, error }), 'Fallback');

  it('prefers the explanation of the server', () => {
    expect(http(500, { detail: 'Quota used up.' })).toBe('Quota used up.');
  });

  it.each([
    [429, 'Too many attempts'],
    [0, 'temporarily unavailable'],
    [503, 'temporarily unavailable'],
    [400, 'Fallback'],
  ])('explains status %i', (status, expected) => {
    expect(http(status)).toContain(expected);
  });

  it('uses the fallback for anything that is not an HTTP error', () => {
    expect(toErrorMessage(new Error('internal'), 'Fallback')).toBe('Fallback');
  });
});
