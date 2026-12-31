import { GuideBody, GuideSummary } from './guide.model';

/** All guides, the most useful first. The text itself is loaded when a guide is opened. */
export const GUIDES: GuideSummary[] = [
  {
    slug: 'one-week-interview-preparation-plan',
    title: 'A 7-Day Plan to Prepare for a Software Interview',
    summary:
      'Prepare for a software interview in seven days with clear daily tasks and time boxes, plus a shorter two-day plan for when the invitation comes late.',
    category: 'Interview Tips',
    tags: ['Preparation', 'Planning', 'Checklist'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/one-week-interview-preparation-plan'),
  },
  {
    slug: 'tell-me-about-yourself',
    title: 'How to Answer "Tell Me About Yourself"',
    summary:
      'Build a clear answer to "Tell me about yourself" with a simple structure, three full samples, steps to cut it to 90 seconds and common follow-ups.',
    category: 'Interview Tips',
    tags: ['Introduction', 'Sample answers', 'Structure'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/tell-me-about-yourself'),
  },
  {
    slug: 'star-method-behavioral-interview-mastery',
    title: 'The STAR Method with Worked Examples',
    summary:
      'Answer behavioral interview questions with the STAR method: worked examples, a weak answer improved step by step, and a way to collect your own stories.',
    category: 'Behavioral',
    tags: ['STAR method', 'Behavioral', 'Storytelling'],
    published: '2026-09-10',
    updated: '2026-12-31',
    minutes: 6,
    load: () => import('./articles/star-method-behavioral-interview-mastery'),
  },
  {
    slug: 'when-you-do-not-know-the-answer',
    title: 'What to Say When You Do Not Know the Answer',
    summary:
      'Learn what to say when you do not know an interview answer: clarify, think aloud, narrow the problem down and be honest, with worked dialogues.',
    category: 'Interview Tips',
    tags: ['Thinking aloud', 'Dialogue examples', 'Honesty'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/when-you-do-not-know-the-answer'),
  },
  {
    slug: 'live-coding-interview-communication',
    title: 'Live Coding: How to Think Aloud While You Solve a Problem',
    summary:
      'Learn to explain your thinking in a live coding interview with a complete C# example, from first questions to tests, plus ways to handle hints and errors.',
    category: 'Coding',
    tags: ['Live coding', 'Communication', 'C#'],
    published: '2026-12-31',
    minutes: 7,
    load: () => import('./articles/live-coding-interview-communication'),
  },
  {
    slug: 'top-coding-interview-patterns-algorithms',
    title: 'Coding Interview Patterns and How to Recognize Them',
    summary:
      'Recognize common coding interview patterns such as sliding window, two pointers and breadth-first search, with C# solutions and the signals that reveal them.',
    category: 'Coding',
    tags: ['Algorithms', 'Patterns', 'C#'],
    published: '2026-09-05',
    updated: '2026-12-31',
    minutes: 7,
    load: () => import('./articles/top-coding-interview-patterns-algorithms'),
  },
  {
    slug: 'system-design-interview-roadmap-distributed-scale',
    title: 'A System Design Interview, Step by Step',
    summary:
      'Follow one system design interview from the first question to the final trade-offs, with requirements, estimates, data model, scaling and failure handling.',
    category: 'System Design',
    tags: ['System design', 'Scalability', 'Capacity planning'],
    published: '2026-09-08',
    updated: '2026-12-31',
    minutes: 7,
    load: () => import('./articles/system-design-interview-roadmap-distributed-scale'),
  },
  {
    slug: 'api-design-interview',
    title: 'Designing a REST API in an Interview',
    summary:
      'Design a booking REST API step by step for your interview: resources, errors, pagination, idempotency keys, ETags, rate limits, security and versioning.',
    category: 'System Design',
    tags: ['REST', 'API design', 'Idempotency'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/api-design-interview'),
  },
  {
    slug: 'sql-interview-guide',
    title: 'SQL Interview Questions with Tested Queries',
    summary:
      'Practice PostgreSQL interview questions on joins, grouping, window functions, NULL, indexes and transactions, with tested queries and common mistakes.',
    category: '.NET & Backend',
    tags: ['SQL', 'PostgreSQL', 'Databases'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/sql-interview-guide'),
  },
  {
    slug: 'ultimate-csharp-dotnet-10-interview-guide',
    title: 'C# and .NET Runtime Questions Explained',
    summary:
      'Understand the C# and .NET questions interviewers like most: memory, garbage collection, async, dependency injection, Span and EF Core, with code examples.',
    category: '.NET & Backend',
    tags: ['C#', '.NET', 'Garbage collection', 'async/await'],
    published: '2026-09-03',
    updated: '2026-12-31',
    minutes: 7,
    load: () => import('./articles/ultimate-csharp-dotnet-10-interview-guide'),
  },
  {
    slug: 'frontend-architecture-angular-21-system-design',
    title: 'Frontend Architecture Interviews with Modern Angular',
    summary:
      'Design a real page in a frontend architecture interview: components, state, signals, loading strategies, Core Web Vitals, accessibility and error states.',
    category: 'Frontend',
    tags: ['Angular', 'Signals', 'Performance'],
    published: '2026-09-01',
    updated: '2026-12-31',
    minutes: 6,
    load: () => import('./articles/frontend-architecture-angular-21-system-design'),
  },
  {
    slug: 'how-ai-interviewers-work-preparation-strategies',
    title: 'How AI Interviewers Work and How to Prepare',
    summary:
      'Learn how AI interviewers process your answers, where they fail, how to speak so that you are understood, and which questions to ask about your data.',
    category: 'AI Prep',
    tags: ['AI interviews', 'Privacy', 'Preparation'],
    published: '2026-09-12',
    updated: '2026-12-31',
    minutes: 6,
    load: () => import('./articles/how-ai-interviewers-work-preparation-strategies'),
  },
  {
    slug: 'phone-and-video-interviews',
    title: 'Phone and Video Interviews Without Technical Surprises',
    summary:
      'Set up camera, sound and notes for a remote interview, handle delay and silence, and know what to say when the connection fails in a call or panel.',
    category: 'Interview Tips',
    tags: ['Remote', 'Video call', 'Setup'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/phone-and-video-interviews'),
  },
  {
    slug: 'interview-nerves',
    title: 'Interview Nerves: What Helps Before and During',
    summary:
      'Use practical steps to handle interview nerves: realistic practice, a plan for the last hour, and simple sentences for when your mind goes blank.',
    category: 'Interview Tips',
    tags: ['Nerves', 'Practice', 'Confidence'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/interview-nerves'),
  },
  {
    slug: 'questions-to-ask-your-interviewer',
    title: 'Questions to Ask Your Interviewer',
    summary:
      'Find useful questions for recruiters, engineers and managers, learn what their answers reveal, and see how to check warning signs before you accept.',
    category: 'Interview Tips',
    tags: ['Questions', 'Warning signs', 'Company culture'],
    published: '2026-12-31',
    minutes: 7,
    load: () => import('./articles/questions-to-ask-your-interviewer'),
  },
  {
    slug: 'first-developer-job-interview',
    title: 'Your First Developer Job Interview',
    summary:
      'Prepare for your first developer interview: what juniors should know, how to present study projects, sample answers and ways to show that you can learn.',
    category: 'Career',
    tags: ['Junior', 'First job', 'Projects'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/first-developer-job-interview'),
  },
  {
    slug: 'developer-resume-that-gets-interviews',
    title: 'A Developer Resume That Leads to Interviews',
    summary:
      'Learn how to structure a developer resume, turn duties into results, match a job description honestly and check that automatic filters can read your file.',
    category: 'Career',
    tags: ['Resume', 'Application', 'Examples'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/developer-resume-that-gets-interviews'),
  },
  {
    slug: 'after-the-interview',
    title: 'After the Interview: Thank-You Notes, Waiting and Offers',
    summary:
      'Know what to do after a job interview: take useful notes, send a thank-you message, follow up, use feedback, handle a rejection and compare job offers.',
    category: 'Career',
    tags: ['Follow-up', 'Feedback', 'Offers'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/after-the-interview'),
  },
  {
    slug: 'salary-negotiation-for-developers',
    title: 'Salary Negotiation for Developers, with Sentences to Use',
    summary:
      'Research your salary range, decide when to name a number, and use ready sentences to negotiate pay and benefits or to decline an offer politely.',
    category: 'Career',
    tags: ['Salary', 'Negotiation', 'Offers'],
    published: '2026-12-31',
    minutes: 8,
    load: () => import('./articles/salary-negotiation-for-developers'),
  },
];

export const loadGuide = async (slug: string): Promise<GuideBody> =>
  (await GUIDES.find((guide) => guide.slug === slug)!.load()).default;
