import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { IconComponent } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { RetentionNoticeComponent } from '../shared/retention-notice/retention-notice.component';

@Component({
  selector: 'app-pricing',
  imports: [RouterLink, IconComponent, SiteHeaderComponent, SiteFooterComponent, RetentionNoticeComponent],
  templateUrl: './pricing.component.html',
  styleUrl: './pricing.component.css',
})
export class PricingComponent {
  protected readonly auth = inject(AuthService);
  protected readonly freeFeatures = [
    '3 mock interviews a day, up to 30 minutes each',
    'Technical, coding, system design, behavioral or recruiter interviews',
    'Voice or keyboard, with hints when you are stuck',
    'Feedback on every answer with a stronger version',
    'Statistics about pace and filler words',
    'Progress over time and a PDF report',
    'All guides and interview questions',
  ];
}
