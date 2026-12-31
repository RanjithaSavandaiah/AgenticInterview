export type GuideCategory =
  'Interview Tips' | 'Career' | 'Behavioral' | 'System Design' | 'Coding' | 'AI Prep' | '.NET & Backend' | 'Frontend';

/** What the list and search engines need to know about a guide. */
export interface GuideSummary {
  slug: string;
  title: string;
  summary: string;
  category: GuideCategory;
  tags: string[];
  /** ISO dates. */
  published: string;
  updated?: string;
  /** Reading time. A test compares it with the length of the article. */
  minutes: number;
  /** Fetches the article when it is opened, so the list stays small. */
  load: () => Promise<{ default: GuideBody }>;
}

export interface GuideSection {
  /** Used in links to the section. */
  id: string;
  title: string;
  /** Trusted HTML from this repository; never put user input here. */
  html: string;
}

export interface GuideBody {
  sections: GuideSection[];
}
