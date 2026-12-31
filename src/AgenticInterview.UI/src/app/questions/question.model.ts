export interface PracticeQuestion {
  /** Used in links to the question. */
  id: string;
  question: string;
  level: 'Junior' | 'Mid' | 'Senior';
  /** What an interviewer wants to find out by asking this. */
  lookingFor: string;
  /** Trusted HTML from this repository; never put user input here. */
  answer: string;
  followUps: string[];
}

export interface QuestionTopic {
  slug: string;
  title: string;
  /** One or two sentences for the overview and for search engines. */
  description: string;
  /** Trusted HTML from this repository: how interviews on this topic usually go and how to prepare. */
  introduction: string;
  questions: PracticeQuestion[];
  /** Mistakes that cost candidates points in this topic. */
  mistakes: string[];
}
