import { Routes } from '@angular/router';
import { authGuard, recruiterGuard } from './auth/auth.guard';
import { GUIDES, loadGuide } from './guides/guide-index';
import { TOPICS, loadTopic } from './questions/topic-index';
import { contentResolver } from './shared/content.resolver';

/** Pages without a `title` describe themselves to search engines, because their content decides. */
export const routes: Routes = [
  {
    path: '',
    title: 'Mock interviews with AI interviewers who ask follow-up questions',
    data: {
      description:
        'Practice job interviews by voice with AI interviewers who read your resume, ask follow-up questions and explain afterwards how each answer could be stronger.',
    },
    loadComponent: () => import('./landing/landing.component').then((m) => m.LandingComponent),
  },
  {
    path: 'guides',
    title: 'Interview guides for developers',
    data: {
      description:
        'Practical guides for every step of an application: preparing, answering, coding, system design, salary negotiation and what to do after the interview.',
    },
    loadComponent: () => import('./guides/guides-list.component').then((m) => m.GuidesListComponent),
  },
  {
    path: 'guides/:slug',
    resolve: { body: contentResolver(GUIDES, loadGuide) },
    loadComponent: () => import('./guides/guide-detail.component').then((m) => m.GuideDetailComponent),
  },
  {
    path: 'questions',
    title: 'Interview questions with answers and follow-ups',
    data: {
      description:
        'Interview questions on C#, Angular, SQL, algorithms, system design, cloud, AI and behavior, each with a strong answer and the follow-up questions to expect.',
    },
    loadComponent: () => import('./questions/topics-list.component').then((m) => m.TopicsListComponent),
  },
  {
    path: 'questions/:slug',
    resolve: { topic: contentResolver(TOPICS, loadTopic) },
    loadComponent: () => import('./questions/topic-detail.component').then((m) => m.TopicDetailComponent),
  },
  {
    path: 'about',
    title: 'About Agentic Interview',
    data: {
      description: 'Who is behind Agentic Interview, how the AI interviewers work and how the guides are written.',
    },
    loadComponent: () => import('./about/about.component').then((m) => m.AboutComponent),
  },
  {
    path: 'contact',
    title: 'Contact',
    data: {
      description: 'Questions, bug reports and ideas for Agentic Interview are welcome. This is how to reach us.',
    },
    loadComponent: () => import('./contact/contact.component').then((m) => m.ContactComponent),
  },
  {
    path: 'privacy-policy',
    title: 'Privacy policy',
    data: {
      description: 'Which data Agentic Interview processes, who receives it, how long it is kept and how to delete it.',
    },
    loadComponent: () => import('./legal/privacy-policy.component').then((m) => m.PrivacyPolicyComponent),
  },
  { path: 'privacy', redirectTo: 'privacy-policy', pathMatch: 'full' },
  { path: 'demo', redirectTo: 'demo/overview', pathMatch: 'full' },
  {
    path: 'demo/:chapterId',
    loadComponent: () => import('./demo/demo.component').then((m) => m.DemoComponent),
  },
  {
    path: 'terms',
    title: 'Terms of service',
    data: { description: 'The rules for using Agentic Interview.' },
    loadComponent: () => import('./legal/terms.component').then((m) => m.TermsComponent),
  },
  { path: 'terms-of-service', redirectTo: 'terms', pathMatch: 'full' },
  {
    path: 'login',
    title: 'Sign in',
    data: { noIndex: true },
    loadComponent: () => import('./auth/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    title: 'Create an account',
    data: { noIndex: true },
    loadComponent: () => import('./auth/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'pricing',
    title: 'Pricing',
    data: {
      description:
        'Agentic Interview is free: three mock interviews a day with detailed feedback, without a credit card.',
    },
    loadComponent: () => import('./pricing/pricing.component').then((m) => m.PricingComponent),
  },
  // Keep personal pages in line with PERSONAL_PAGES in app.routes.server.ts.
  {
    path: 'start',
    title: 'Set up your interview',
    data: { noIndex: true },
    loadComponent: () => import('./setup-interview/setup-interview.component').then((m) => m.SetupInterviewComponent),
    canActivate: [authGuard],
  },
  {
    path: 'interview/:sessionId',
    title: 'Interview',
    data: { noIndex: true },
    loadComponent: () => import('./interview-room/interview-room').then((m) => m.InterviewRoom),
    canActivate: [authGuard],
  },
  {
    path: 'interviews/:sessionId',
    title: 'Feedback',
    data: { noIndex: true },
    loadComponent: () => import('./debrief/debrief.component').then((m) => m.DebriefComponent),
    canActivate: [authGuard],
  },
  {
    path: 'progress',
    title: 'My interviews',
    data: { noIndex: true },
    loadComponent: () => import('./progress/progress.component').then((m) => m.ProgressComponent),
    canActivate: [authGuard],
  },
  {
    path: 'account',
    title: 'Your account',
    data: { noIndex: true },
    loadComponent: () => import('./account/account.component').then((m) => m.AccountComponent),
    canActivate: [authGuard],
  },
  {
    path: 'hr-dashboard',
    title: 'HR dashboard',
    data: { noIndex: true },
    loadComponent: () => import('./hr-dashboard/hr-dashboard').then((m) => m.HrDashboard),
    canActivate: [recruiterGuard],
  },
  {
    path: 'not-found',
    title: 'Page not found',
    data: { noIndex: true },
    loadComponent: () => import('./not-found/not-found.component').then((m) => m.NotFoundComponent),
  },
  {
    path: '**',
    title: 'Page not found',
    data: { noIndex: true },
    loadComponent: () => import('./not-found/not-found.component').then((m) => m.NotFoundComponent),
  },
];
