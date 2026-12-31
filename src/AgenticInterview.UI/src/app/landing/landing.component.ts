import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../auth/auth.service';
import { GUIDES } from '../guides/guide-index';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { IconComponent, IconName } from '../shared/icon/icon.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';

const FEATURES: { icon: IconName; title: string; text: string }[] = [
  {
    icon: 'message-square',
    title: 'Real follow-up questions',
    text: 'The interviewers react to what you say: they ask for an example when you are vague, dig deeper when you are strong, and help when you are stuck. They do not ask the same thing twice.',
  },
  {
    icon: 'target',
    title: 'Feedback on every answer',
    text: 'A score, what worked, what was missing and a stronger version of your own answer. Quotes are checked against what you really said.',
  },
  {
    icon: 'layers',
    title: 'Six kinds of interview',
    text: 'Mixed, technical, coding, system design, behavioral or a first call with a recruiter, from junior to lead, with a friendly, neutral or challenging interviewer.',
  },
  {
    icon: 'line-chart',
    title: 'It remembers what to practice',
    text: 'Topics you found difficult come up again in your next interview, so you notice your progress.',
  },
  {
    icon: 'mic',
    title: 'Voice, pace and filler words',
    text: 'Speak as you would in a real interview. Afterwards you see how fast you spoke and which filler words you used.',
  },
  {
    icon: 'bot',
    title: 'See what interviewers write down',
    text: 'After a practice interview you can read the notes of the agents in the background: the fact checker, the code reviewer and the observer.',
  },
];

@Component({
  selector: 'app-landing',
  imports: [RouterLink, AdBannerComponent, IconComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.css',
})
export class LandingComponent {
  protected readonly auth = inject(AuthService);
  protected readonly features = FEATURES;
  protected readonly guides = GUIDES.slice(0, 5);
}
