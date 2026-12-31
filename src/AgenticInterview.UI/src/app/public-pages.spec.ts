import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Meta, Title } from '@angular/platform-browser';
import { Router, TitleStrategy, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { App } from './app';
import { appConfig } from './app.config';
import { routes } from './app.routes';
import { AuthService } from './auth/auth.service';
import { GUIDES, loadGuide } from './guides/guide-index';
import { TOPICS, loadTopic } from './questions/topic-index';
import { PageTitleStrategy } from './shared/seo/page-title.strategy';
import { settle, user } from './testing/fakes';

describe('Public pages', () => {
  const auth = {
    ready: Promise.resolve(),
    user: signal<ReturnType<typeof user> | null>(null),
    isLoggedIn: signal(false),
    isRecruiter: signal(false),
    isFreeUser: signal(false),
    isProUser: signal(false),
    showAds: vi.fn(() => true),
    logout: vi.fn(async () => auth.isLoggedIn.set(false)),
  };
  const ads = window as unknown as { adsbygoogle?: object[] };

  let harness: RouterTestingHarness;
  const page = () => harness.routeNativeElement!;

  beforeEach(async () => {
    delete ads.adsbygoogle;
    auth.showAds.mockReturnValue(true);
    [auth.isLoggedIn, auth.isRecruiter, auth.isFreeUser, auth.isProUser].forEach((flag) => flag.set(false));
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes, withComponentInputBinding()),
        { provide: AuthService, useValue: auth },
        { provide: TitleStrategy, useClass: PageTitleStrategy },
      ],
    });
    harness = await RouterTestingHarness.create();
  });

  it.each([
    ['/', 'Ace Your Next Interview'],
    ['/guides', 'Guides'],
    ['/questions', 'Interview questions with answers'],
    ['/about', 'About'],
    ['/contact', 'Get in Touch'],
    ['/privacy', 'Privacy Policy'],
    ['/terms-of-service', 'Terms'],
    ['/pricing', 'Three mock interviews a day'],
    ['/login', 'Welcome Back'],
    ['/register', 'Create Your Account'],
    ['/no-such-page', 'This page does not exist'],
    ['/guides/unknown', 'This page does not exist'],
    ['/questions/unknown', 'This page does not exist'],
  ])('%s shows "%s"', async (url, expected) => {
    await harness.navigateByUrl(url);
    expect(page().textContent).toContain(expected);
  });

  it.each(['/start', '/interview/1', '/interviews/1', '/progress', '/account', '/hr-dashboard'])(
    '%s requires signing in',
    async (url) => {
      await harness.navigateByUrl(url);
      expect(TestBed.inject(Router).url).toContain('/login?returnUrl=');
    },
  );

  it('opens the protected pages for those who may see them', async () => {
    auth.isLoggedIn.set(true);
    auth.isRecruiter.set(true);

    for (const [url, element] of [
      ['/start', 'app-setup-interview'],
      ['/interview/1', 'app-interview-room'],
      ['/interviews/1', 'app-debrief'],
      ['/progress', 'app-progress'],
      ['/account', 'app-account'],
      ['/hr-dashboard', 'app-hr-dashboard'],
    ]) {
      await harness.navigateByUrl(url);
      expect(page().tagName.toLowerCase()).toBe(element);
    }
  });

  it('adapts the header to the user', async () => {
    await harness.navigateByUrl('/about');
    const header = () => page().querySelector('app-site-header')!.textContent!;
    expect(header()).toContain('Sign In');

    auth.isLoggedIn.set(true);
    harness.detectChanges();
    expect(header()).toContain('Start Interview');
    expect(header()).not.toContain('Dashboard');

    auth.isRecruiter.set(true);
    harness.detectChanges();
    expect(header()).toContain('Dashboard');

    page().querySelector<HTMLButtonElement>('app-site-header button.nav-btn')!.click();
    await harness.fixture.whenStable();
    expect(auth.logout).toHaveBeenCalled();
    expect(TestBed.inject(Router).url).toBe('/');
  });

  it('closes the menu for small screens with every navigation', async () => {
    await harness.navigateByUrl('/about');
    const menu = () => page().querySelector<HTMLButtonElement>('.menu-btn')!;
    menu().click();
    await harness.fixture.whenStable();
    expect(menu().getAttribute('aria-expanded')).toBe('true');

    await harness.navigateByUrl('/about#top');
    await harness.fixture.whenStable();
    expect(menu().getAttribute('aria-expanded')).toBe('false');
  });

  describe('Ads', () => {
    const scripts = () => document.head.querySelectorAll('script[src*=adsbygoogle]').length;

    beforeEach(() => document.head.querySelectorAll('script[src*=adsbygoogle]').forEach((script) => script.remove()));

    it('are shown to visitors, and the script is loaded once', async () => {
      await harness.navigateByUrl('/');
      await settle();
      expect(page().querySelectorAll('ins')).toHaveLength(1);

      await harness.navigateByUrl(`/guides/${GUIDES[0].slug}`);
      await settle();
      expect(page().querySelectorAll('ins')).toHaveLength(2);
      expect(ads.adsbygoogle).toHaveLength(3);
      expect(scripts()).toBe(1);
    });

    it('are not shown to those who pay', async () => {
      auth.showAds.mockReturnValue(false);
      await harness.navigateByUrl('/');
      await settle();

      expect(page().querySelector('app-ad-banner')!.children).toHaveLength(0);
      expect(scripts()).toBe(0);
    });

    it.each(['/login', '/register', '/contact', '/privacy-policy', '/terms', '/pricing', '/no-such-page'])(
      'never appear on %s, where there is nothing to read',
      async (url) => {
        await harness.navigateByUrl(url);
        expect(page().querySelector('app-ad-banner')).toBeNull();
      },
    );
  });

  it('offers to change the consent for ads', async () => {
    const open = vi.spyOn(window, 'open').mockReturnValue(null);
    const google = window as unknown as { googlefc?: object };
    await harness.navigateByUrl('/about');
    const button = page().querySelector<HTMLButtonElement>('app-site-footer button')!;

    button.click();
    expect(open).toHaveBeenCalledWith('https://adssettings.google.com', '_blank', 'noopener');

    const showRevocationMessage = vi.fn();
    google.googlefc = { showRevocationMessage };
    button.click();
    expect(showRevocationMessage).toHaveBeenCalled();
    delete google.googlefc;
  });

  it('says clearly that results are not kept', async () => {
    for (const url of ['/pricing', '/register']) {
      await harness.navigateByUrl(url);
      expect(page().querySelector('app-retention-notice')!.textContent).toContain('deleted after 30 days');
    }
  });

  it('describes every page to search engines', async () => {
    const head = (selector: string) => document.head.querySelector(selector);
    await harness.navigateByUrl('/about?source=mail#top');
    expect(TestBed.inject(Title).getTitle()).toBe('About Agentic Interview | Agentic Interview');
    expect(head('link[rel=canonical]')!.getAttribute('href')).toMatch(/onrender\.com\/about$/);
    expect(head('meta[name=robots]')!.getAttribute('content')).toContain('index, follow');
    expect(head('script[type="application/ld+json"]')).toBeNull();

    await harness.navigateByUrl('/login');
    expect(head('meta[name=robots]')!.getAttribute('content')).toBe('noindex');
    expect(document.head.querySelectorAll('link[rel=canonical]')).toHaveLength(1);
  });

  describe('Guides', () => {
    const cards = () => page().querySelectorAll('.guide-card').length;

    async function search(text: string): Promise<void> {
      const field = page().querySelector<HTMLInputElement>('input')!;
      field.value = text;
      field.dispatchEvent(new Event('input'));
      await harness.fixture.whenStable();
    }

    it('can be filtered by text and category', async () => {
      await harness.navigateByUrl('/guides');
      expect(cards()).toBe(GUIDES.length);

      await search(GUIDES[0].title);
      expect(cards()).toBe(1);

      await search('');
      const category = [...page().querySelectorAll('button')].find(
        (button) => button.textContent!.trim() === GUIDES[0].category,
      )!;
      category.click();
      harness.detectChanges();
      expect(cards()).toBe(GUIDES.filter((guide) => guide.category === GUIDES[0].category).length);
    });

    it('can be reset when nothing matches', async () => {
      await harness.navigateByUrl('/guides');
      await search('no such guide');
      expect(cards()).toBe(0);

      [...page().querySelectorAll('button')].find((button) => button.textContent!.includes('Reset'))!.click();
      harness.detectChanges();
      expect(cards()).toBe(GUIDES.length);
    });

    it('describe themselves to search engines and link within the page', async () => {
      const [guide] = GUIDES;
      const { sections } = await loadGuide(guide.slug);
      await harness.navigateByUrl(`/guides/${guide.slug}`);
      await harness.fixture.whenStable();

      expect(TestBed.inject(Title).getTitle()).toContain(guide.title);
      expect(TestBed.inject(Meta).getTag('name=description')!.content).toBe(guide.summary);
      const data = JSON.parse(document.head.querySelector('script[type="application/ld+json"]')!.textContent!);
      expect([data['@type'], data.dateModified]).toEqual(['Article', guide.published]);
      expect(page().querySelector(`[href="/guides/${guide.slug}#${sections[0].id}"]`)).not.toBeNull();
      expect(page().querySelector(`#${sections[0].id}`)).not.toBeNull();
    });

    it('show when they were updated', async () => {
      await harness.navigateByUrl(`/guides/${GUIDES.find((guide) => guide.updated)!.slug}`);
      expect(page().textContent).toContain('Updated');
    });

    it.each(GUIDES)(
      '$slug is substantial, honest about its length and has working links',
      async ({ slug, minutes, summary }) => {
        const { sections } = await loadGuide(slug);
        const html = sections.map((section) => section.html).join(' ');
        const words = html
          .replace(/<[^>]+>/g, ' ')
          .split(/\s+/)
          .filter(Boolean).length;

        expect(words).toBeGreaterThan(1_000);
        expect(minutes).toBe(Math.round(words / 200));
        expect(summary.length).toBeGreaterThan(110);
        expect(summary.length).toBeLessThanOrEqual(165);
        expect(new Set(sections.map((section) => section.id)).size).toBe(sections.length);
        for (const [, target] of html.matchAll(/href="\/guides\/([^"#]+)/g)) {
          expect(GUIDES.map((guide) => guide.slug)).toContain(target);
        }
      },
    );
  });

  describe('Questions', () => {
    it.each(TOPICS)('$slug is listed correctly and complete', async ({ slug, title, description }) => {
      const topic = await loadTopic(slug);

      expect(topic).toMatchObject({ slug, title, description });
      expect(topic.questions.length).toBeGreaterThanOrEqual(8);
      expect(new Set(topic.questions.map((question) => question.id)).size).toBe(topic.questions.length);
      expect(topic.questions.every((question) => question.followUps.length >= 2)).toBe(true);
    });

    it('are shown with their answers and follow-ups', async () => {
      const topic = await loadTopic(TOPICS[0].slug);
      await harness.navigateByUrl(`/questions/${topic.slug}`);
      await harness.fixture.whenStable();

      expect(page().querySelectorAll('.question')).toHaveLength(topic.questions.length);
      expect(page().textContent).toContain(topic.questions[0].followUps[0]);
      expect(page().querySelectorAll('.others a')).toHaveLength(TOPICS.length - 1);
      const data = JSON.parse(document.head.querySelector('script[type="application/ld+json"]')!.textContent!);
      expect(data.mainEntity).toHaveLength(topic.questions.length);
      expect(data.mainEntity[0].acceptedAnswer.text).not.toContain('<p>');
    });
  });

  it('hands contact messages to the mail program', async () => {
    const open = vi.spyOn(window, 'open').mockReturnValue(null);
    await harness.navigateByUrl('/contact');
    for (const [selector, value] of [
      ['#name', 'Ada'],
      ['#message', 'Hi & bye'],
    ]) {
      const field = page().querySelector<HTMLInputElement>(selector)!;
      field.value = value;
      field.dispatchEvent(new Event('input'));
    }
    page().querySelector('form')!.dispatchEvent(new Event('submit'));
    harness.detectChanges();

    expect(open).toHaveBeenCalledWith(
      'mailto:support@agenticinterview.com?subject=General%20Inquiry&body=Hi%20%26%20bye%0A%0AAda',
      '_self',
    );
    expect(page().textContent).toContain('mail program should have opened');
  });

  it('are hosted by the application shell', () => {
    expect(appConfig.providers.length).toBeGreaterThan(0);
    expect(TestBed.createComponent(App).nativeElement.querySelector('router-outlet')).not.toBeNull();
  });
});
