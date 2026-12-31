import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { settle, user } from '../testing/fakes';
import { authGuard, recruiterGuard } from './auth.guard';
import { AuthService, User } from './auth.service';
import { LoginComponent } from './login.component';
import { RegisterComponent } from './register.component';

@Component({ template: '' })
class Page {}

describe('Authentication', () => {
  let http: HttpTestingController;
  let auth: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClientTesting(),
        provideRouter(
          [
            { path: '', pathMatch: 'full', component: Page },
            { path: 'login', component: LoginComponent },
            { path: 'register', component: RegisterComponent },
            { path: 'start', component: Page, canActivate: [authGuard] },
            { path: 'hr-dashboard', component: Page, canActivate: [recruiterGuard] },
          ],
          withComponentInputBinding(),
        ),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    auth = TestBed.inject(AuthService);
  });

  const answerSession = (current: User | null) => http.expectOne('/api/auth/me').flush(current);

  describe('AuthService', () => {
    it('restores the session', async () => {
      answerSession(user({ role: 'Recruiter', tier: 'Pro', showAds: false }));
      await auth.ready;

      expect([auth.isLoggedIn(), auth.isRecruiter(), auth.isProUser(), auth.isFreeUser(), auth.showAds()]).toEqual([
        true,
        true,
        true,
        false,
        false,
      ]);
    });

    it('treats a visitor or an unreachable server as signed out', async () => {
      http.expectOne('/api/auth/me').error(new ProgressEvent('error'));
      await auth.ready;

      expect(auth.user()).toBeNull();
      expect(auth.showAds()).toBe(true);
    });

    it('forgets a deleted account', async () => {
      answerSession(user());
      await auth.ready;

      const done = auth.deleteAccount('secret');
      const request = http.expectOne('/api/auth/delete-account');
      expect(request.request.body).toEqual({ password: 'secret' });
      request.flush(null);
      await done;

      expect(auth.isLoggedIn()).toBe(false);
    });

    it('signs out', async () => {
      answerSession(user());
      await auth.ready;

      const done = auth.logout();
      http.expectOne('/api/auth/logout').flush(null);
      await done;

      expect(auth.isLoggedIn()).toBe(false);
    });
  });

  describe('Guards', () => {
    it.each([
      ['/start', null, '/login?returnUrl=%2Fstart'],
      ['/start', user(), '/start'],
      ['/hr-dashboard', null, '/login?returnUrl=%2Fhr-dashboard'],
      ['/hr-dashboard', user(), '/'],
      ['/hr-dashboard', user({ role: 'Recruiter' }), '/hr-dashboard'],
    ])('open %s and end at the right page', async (url, current, expected) => {
      const navigation = TestBed.inject(Router).navigateByUrl(url);
      await settle();

      // The guard has to wait: right after a reload the session is not known yet.
      answerSession(current);
      await navigation;

      expect(TestBed.inject(Router).url).toBe(expected);
    });
  });

  describe('Forms', () => {
    async function open(url: string, values: Record<string, string>) {
      answerSession(null);
      const harness = await RouterTestingHarness.create(url);
      const page = harness.routeNativeElement!;
      for (const [id, value] of Object.entries(values)) {
        const input = page.querySelector<HTMLInputElement>(`#${id}`)!;
        input.value = value;
        input.dispatchEvent(new Event('input'));
      }
      page.querySelector('form')!.dispatchEvent(new Event('submit'));
      await settle();
      return { harness, page };
    }

    it('sign in and continue where the visitor wanted to go', async () => {
      await open('/login?returnUrl=%2Fhr-dashboard', { email: 'ada@example.com', password: 'password1' });

      const request = http.expectOne('/api/auth/login');
      expect(request.request.body).toEqual({ email: 'ada@example.com', password: 'password1' });
      request.flush(user({ role: 'Recruiter' }));
      await settle();

      expect(TestBed.inject(Router).url).toBe('/hr-dashboard');
    });

    it('show why signing in failed', async () => {
      const { harness, page } = await open('/login', { email: 'ada@example.com', password: 'wrong' });
      expect(page.querySelector('button')!.textContent).toContain('Signing in');

      http.expectOne('/api/auth/login').flush({ detail: 'Incorrect.' }, { status: 401, statusText: 'Unauthorized' });
      await settle();
      harness.detectChanges();

      expect(page.querySelector('.error-message')!.textContent).toContain('Incorrect.');
      expect(page.querySelector('button')!.disabled).toBe(false);
    });

    it('sign in without a target opens the setup page', async () => {
      await open('/login', { email: 'ada@example.com', password: 'password1' });
      http.expectOne('/api/auth/login').flush(user());
      await settle();

      expect(TestBed.inject(Router).url).toBe('/start');
    });

    it('register and open the setup page', async () => {
      await open('/register', { displayName: 'Ada', email: 'ada@example.com', password: 'password1' });

      const request = http.expectOne('/api/auth/register');
      expect(request.request.body).toEqual({ email: 'ada@example.com', password: 'password1', displayName: 'Ada' });
      request.flush(user());
      await settle();

      expect(TestBed.inject(Router).url).toBe('/start');
    });

    it('explain what is missing instead of asking the server', async () => {
      const { page } = await open('/register', { email: 'ada', password: 'short' });

      expect([...page.querySelectorAll('.field-error')].map((error) => error.textContent)).toEqual([
        'This does not look like an email address.',
        'Please use at least 8 characters.',
      ]);
      http.expectNone('/api/auth/register');
    });

    it('show why registering failed', async () => {
      const { harness, page } = await open('/register', { email: 'ada@example.com', password: 'password1' });
      expect(page.querySelector('button')!.textContent).toContain('Creating account');

      http.expectOne('/api/auth/register').flush(null, { status: 400, statusText: 'Bad Request' });
      await settle();
      harness.detectChanges();

      expect(page.querySelector('.error-message')!.textContent).toContain('Registration failed');
    });
  });
});
