import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { TOPICS } from './topic-index';

@Component({
  selector: 'app-topics-list',
  imports: [RouterLink, AdBannerComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './topics-list.component.html',
  styleUrl: './questions.css',
})
export class TopicsListComponent {
  protected readonly topics = TOPICS;
}
