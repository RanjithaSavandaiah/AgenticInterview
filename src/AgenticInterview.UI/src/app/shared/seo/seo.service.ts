import { DOCUMENT, Service, inject } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { SITE_NAME, SITE_URL } from './site';

export interface PageDescription {
  title: string;
  description: string;
  /** Path without query or fragment, starting with a slash. */
  path: string;
  /** Keeps tools and personal pages out of search results. */
  noIndex?: boolean;
  /** Facts for search engines in the vocabulary of schema.org. */
  structuredData?: object;
}

/** Tells browsers and search engines what the current page is about. */
@Service()
export class Seo {
  private readonly document = inject(DOCUMENT);
  private readonly title = inject(Title);
  private readonly meta = inject(Meta);

  describe(page: PageDescription): void {
    const url = SITE_URL + (page.path === '/' ? '' : page.path);
    this.title.setTitle(page.title === SITE_NAME ? page.title : `${page.title} | ${SITE_NAME}`);
    this.meta.updateTag({ name: 'description', content: page.description });
    this.meta.updateTag({
      name: 'robots',
      content: page.noIndex ? 'noindex' : 'index, follow, max-image-preview:large',
    });
    this.meta.updateTag({ property: 'og:title', content: page.title });
    this.meta.updateTag({ property: 'og:description', content: page.description });
    this.meta.updateTag({ property: 'og:url', content: url });
    this.setElement('link[rel="canonical"]', () => {
      const link = this.document.createElement('link');
      link.rel = 'canonical';
      link.href = url;
      return link;
    });
    this.setElement('script[type="application/ld+json"]', () => {
      if (!page.structuredData) {
        return null;
      }
      const script = this.document.createElement('script');
      script.type = 'application/ld+json';
      // Escaped, so that a text containing "</script>" cannot end the element.
      script.text = JSON.stringify({ '@context': 'https://schema.org', ...page.structuredData }).replaceAll(
        '<',
        '\\u003c',
      );
      return script;
    });
  }

  private setElement(selector: string, create: () => HTMLElement | null): void {
    this.document.head.querySelector(selector)?.remove();
    const element = create();
    if (element) {
      // The DOM used for prerendering does not know append().
      this.document.head.appendChild(element);
    }
  }
}
