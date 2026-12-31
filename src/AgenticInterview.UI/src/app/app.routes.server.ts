import { RenderMode, ServerRoute } from '@angular/ssr';
import { GUIDES } from './guides/guide-index';
import { TOPICS } from './questions/topic-index';

const DEMO_CHAPTERS = [
  'overview',
  'live',
  'patterns',
  'agentic',
  'maf',
  'rag',
  'observability',
  'responsible',
  'dotnet',
  'angular',
  'responsive',
];

/** Personal pages are rendered in the browser. SpaHosting.cs on the server has the same list. */
const PERSONAL_PAGES = [
  'start',
  'interview/:sessionId',
  'interviews/:sessionId',
  'progress',
  'account',
  'hr-dashboard',
];

export const serverRoutes: ServerRoute[] = [
  ...PERSONAL_PAGES.map((path) => ({ path, renderMode: RenderMode.Client as const })),
  {
    path: 'guides/:slug',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => GUIDES.map(({ slug }) => ({ slug })),
  },
  {
    path: 'questions/:slug',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => TOPICS.map(({ slug }) => ({ slug })),
  },
  {
    path: 'demo/:chapterId',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => DEMO_CHAPTERS.map((chapterId) => ({ chapterId })),
  },
  { path: '**', renderMode: RenderMode.Prerender },
];
