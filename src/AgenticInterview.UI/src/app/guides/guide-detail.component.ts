import { DatePipe } from '@angular/common';
import { Component, computed, effect, inject, input } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { Seo } from '../shared/seo/seo.service';
import { SITE_NAME, SITE_URL } from '../shared/seo/site';
import { GUIDES } from './guide-index';
import { GuideBody } from './guide.model';

/** The first ad comes after this many sections, when the reader has already got something. */
const SECTIONS_BEFORE_AD = 2;

@Component({
  selector: 'app-guide-detail',
  imports: [DatePipe, RouterLink, IconComponent, AdBannerComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './guide-detail.component.html',
  styleUrl: './guide-detail.component.css',
})
export class GuideDetailComponent {
  private readonly sanitizer = inject(DomSanitizer);

  readonly slug = input.required<string>();
  /** Provided by the resolver of the route. */
  readonly body = input.required<GuideBody>();

  protected readonly guide = computed(() => GUIDES.find((guide) => guide.slug === this.slug())!);
  protected readonly related = computed(() => {
    const { slug, category } = this.guide();
    const others = GUIDES.filter((guide) => guide.slug !== slug);
    return others.toSorted((a, b) => Number(b.category === category) - Number(a.category === category)).slice(0, 3);
  });

  // The articles are part of this repository. Sanitizing them would only remove harmless attributes.
  protected readonly sections = computed(() =>
    this.body().sections.map((section, index) => ({
      ...section,
      content: this.sanitizer.bypassSecurityTrustHtml(section.html),
      isFollowedByAd: index + 1 === SECTIONS_BEFORE_AD,
    })),
  );

  constructor() {
    const seo = inject(Seo);
    effect(() => {
      const guide = this.guide();
      seo.describe({
        title: guide.title,
        description: guide.summary,
        path: `/guides/${guide.slug}`,
        structuredData: {
          '@type': 'Article',
          headline: guide.title,
          description: guide.summary,
          datePublished: guide.published,
          dateModified: guide.updated ?? guide.published,
          mainEntityOfPage: `${SITE_URL}/guides/${guide.slug}`,
          author: {
            '@type': 'Person',
            name: 'Ranjitha Savandaiah',
            url: 'https://www.linkedin.com/in/ranjitha-savandaiah',
          },
          publisher: { '@type': 'Organization', name: SITE_NAME, url: SITE_URL },
        },
      });
    });
  }
}
