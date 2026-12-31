import { Component, computed, effect, inject, input } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { AdBannerComponent } from '../shared/ad-banner/ad-banner.component';
import { SiteFooterComponent } from '../shared/layout/site-footer.component';
import { SiteHeaderComponent } from '../shared/layout/site-header.component';
import { Seo } from '../shared/seo/seo.service';
import { QuestionTopic } from './question.model';
import { TOPICS } from './topic-index';

const plainText = (html: string) =>
  html
    .replace(/<[^>]+>/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();

@Component({
  selector: 'app-topic-detail',
  imports: [RouterLink, AdBannerComponent, SiteHeaderComponent, SiteFooterComponent],
  templateUrl: './topic-detail.component.html',
  styleUrl: './questions.css',
})
export class TopicDetailComponent {
  private readonly sanitizer = inject(DomSanitizer);

  /** Provided by the resolver of the route. */
  readonly topic = input.required<QuestionTopic>();

  // The texts are part of this repository. Sanitizing them would only remove harmless attributes.
  protected readonly introduction = computed(() => this.sanitizer.bypassSecurityTrustHtml(this.topic().introduction));
  protected readonly questions = computed(() => {
    const { questions } = this.topic();
    return questions.map((question, index) => ({
      ...question,
      html: this.sanitizer.bypassSecurityTrustHtml(question.answer),
      isFollowedByAd: index + 1 === Math.floor(questions.length / 2),
    }));
  });
  protected readonly otherTopics = computed(() => TOPICS.filter((topic) => topic.slug !== this.topic().slug));

  constructor() {
    const seo = inject(Seo);
    effect(() => {
      const { slug, title, description, questions } = this.topic();
      seo.describe({
        title: `${title}: interview questions and answers`,
        description,
        path: `/questions/${slug}`,
        structuredData: {
          '@type': 'FAQPage',
          mainEntity: questions.map(({ question, answer }) => ({
            '@type': 'Question',
            name: question,
            acceptedAnswer: { '@type': 'Answer', text: plainText(answer) },
          })),
        },
      });
    });
  }
}
