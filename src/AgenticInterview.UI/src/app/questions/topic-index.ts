import { QuestionTopic } from './question.model';

export interface TopicSummary {
  slug: string;
  title: string;
  description: string;
  load: () => Promise<{ default: QuestionTopic }>;
}

/** All question topics. The questions are loaded when a topic is opened; a test keeps both in line. */
export const TOPICS: TopicSummary[] = [
  {
    slug: 'csharp-dotnet',
    title: 'C# and .NET',
    description:
      'C# and .NET interview questions with worked answers: value and reference types, LINQ, async, dependency injection, EF Core, unions, concurrency and memory problems.',
    load: () => import('./topics/csharp-dotnet'),
  },
  {
    slug: 'angular-frontend',
    title: 'Angular and frontend',
    description:
      'Angular interview questions with worked answers: signals, component communication, change detection, RxJS, data loading, accessible dialogs, performance and frontend security.',
    load: () => import('./topics/angular-frontend'),
  },
  {
    slug: 'javascript-typescript',
    title: 'JavaScript and TypeScript',
    description:
      'JavaScript and TypeScript interview questions with worked answers: closures, copies, the event loop, this, promises, unknown, discriminated unions and generics.',
    load: () => import('./topics/javascript-typescript'),
  },
  {
    slug: 'sql-databases',
    title: 'SQL and databases',
    description:
      'SQL interview questions with worked answers in PostgreSQL: joins, grouping, window functions, indexes, data modeling, race conditions, query plans and safe migrations.',
    load: () => import('./topics/sql-databases'),
  },
  {
    slug: 'algorithms-data-structures',
    title: 'Algorithms and data structures',
    description:
      'Coding interview questions with worked C# answers: hash tables, binary search, sliding window, breadth-first search, heaps, dynamic programming and an LRU cache.',
    load: () => import('./topics/algorithms-data-structures'),
  },
  {
    slug: 'system-design',
    title: 'System design',
    description:
      'System design interview questions with worked answers on requirements, load balancing, caching, queues, scaling databases and complete design exercises.',
    load: () => import('./topics/system-design'),
  },
  {
    slug: 'devops-cloud',
    title: 'DevOps and cloud',
    description:
      'DevOps and cloud interview questions with worked answers on CI/CD, containers, Kubernetes, infrastructure as code, safe releases, secrets, SLOs and recovery.',
    load: () => import('./topics/devops-cloud'),
  },
  {
    slug: 'ai-engineering',
    title: 'AI engineering',
    description:
      'AI engineering interview questions with worked answers on tokens, RAG, evaluation, structured output, agents, prompt injection, cost and latency.',
    load: () => import('./topics/ai-engineering'),
  },
  {
    slug: 'behavioral',
    title: 'Behavioral questions',
    description:
      'Behavioral interview questions with example answers and explanations: mistakes, conflict, deadlines, feedback, uncertain decisions, influence and priorities.',
    load: () => import('./topics/behavioral'),
  },
  {
    slug: 'hr-screening',
    title: 'Recruiter and HR screening',
    description:
      'Recruiter screening questions with example answers: introduction, motivation, strengths, weaknesses, career gaps, changing jobs, salary and notice period.',
    load: () => import('./topics/hr-screening'),
  },
];

export const loadTopic = async (slug: string): Promise<QuestionTopic> =>
  (await TOPICS.find((topic) => topic.slug === slug)!.load()).default;
