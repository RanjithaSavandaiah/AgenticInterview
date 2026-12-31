import { inject } from '@angular/core';
import { RedirectCommand, ResolveFn, Router } from '@angular/router';

/** Loads the text of an article before its page is shown. Unknown addresses end at the "not found" page. */
export const contentResolver =
  <T>(index: readonly { slug: string }[], load: (slug: string) => Promise<T>): ResolveFn<T> =>
  (route) => {
    const router = inject(Router);
    const slug = route.paramMap.get('slug')!;
    return index.some((entry) => entry.slug === slug)
      ? load(slug)
      : new RedirectCommand(router.parseUrl('/not-found'), { skipLocationChange: true });
  };
