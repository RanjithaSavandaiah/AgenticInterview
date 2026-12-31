import { DatePipe } from '@angular/common';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { GUIDES } from './guide-index';

const ALL = 'All';

@Component({
  selector: 'app-guides-list',
  imports: [DatePipe, RouterLink, IconComponent, AdBannerComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './guides-list.component.html',
  styleUrl: './guides-list.component.css',
})
export class GuidesListComponent {
  protected readonly categories = [ALL, ...new Set(GUIDES.map((guide) => guide.category))];
  protected readonly searchQuery = signal('');
  protected readonly selectedCategory = signal(ALL);

  protected readonly filteredGuides = computed(() => {
    const query = this.searchQuery().toLowerCase().trim();
    const category = this.selectedCategory();

    return GUIDES.filter(
      (guide) =>
        (category === ALL || guide.category === category) &&
        [guide.title, guide.summary, ...guide.tags].some((text) => text.toLowerCase().includes(query)),
    );
  });
}
