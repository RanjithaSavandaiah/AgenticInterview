import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { Seo } from '../shared/seo/seo.service';
import { LiveDemoComponent } from './live-demo.component';
import { ResponsiveDemoComponent } from './responsive-demo.component';

interface Chapter {
  id: string;
  title: string;
  lead: string;
  /** For the person who presents the demo. */
  notes: string;
  items: {
    name: string;
    /** Which version of the platform introduced the feature. */
    since?: string;
    text: string;
    file: string;
    /** Lines copied from `file`. ShowcaseTests makes sure that they are still there. */
    code: string[];
  }[];
}

const SOURCE = 'https://github.com/RanjithaSavandaiah/AgenticInterview/blob/main/';

/** A guided tour through the application, made to be presented: one chapter per page, arrow keys to move on. */
@Component({
  selector: 'app-demo',
  imports: [
    RouterLink,
    RouterLinkActive,
    AdBannerComponent,
    SiteHeaderComponent,
    SiteFooterComponent,
    LiveDemoComponent,
    ResponsiveDemoComponent,
  ],
  templateUrl: './demo.component.html',
  styleUrl: './demo.component.css',
  host: { '(document:keydown)': 'navigate($event)' },
})
export class DemoComponent {
  private readonly router = inject(Router);

  readonly chapterId = input.required<string>();

  protected readonly source = SOURCE;
  protected readonly showcase = httpResource<Chapter[]>(() => '/assets/demo/showcase.json');
  protected readonly chapters = computed(() => (this.showcase.hasValue() ? this.showcase.value() : []));

  private readonly index = computed(() =>
    Math.max(
      0,
      this.chapters().findIndex((chapter) => chapter.id === this.chapterId()),
    ),
  );
  protected readonly chapter = computed(() => this.chapters().at(this.index()));
  protected readonly previous = computed(() => this.chapters()[this.index() - 1]);
  protected readonly next = computed(() => this.chapters()[this.index() + 1]);

  constructor() {
    const seo = inject(Seo);
    effect(() => {
      const chapter = this.chapter();
      if (chapter) {
        seo.describe({
          title: `${chapter.title}: how it is built`,
          description: chapter.lead,
          path: `/demo/${chapter.id}`,
        });
      }
    });
  }

  protected navigate(event: KeyboardEvent): void {
    // Inside a field, such as the slider of the last chapter, the arrow keys have another meaning.
    if (event.target instanceof HTMLInputElement) {
      return;
    }

    const target = { ArrowLeft: this.previous(), ArrowRight: this.next() }[event.key];
    if (target) {
      void this.router.navigate(['/demo', target.id]);
    }
  }
}
