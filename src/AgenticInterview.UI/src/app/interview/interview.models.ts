export type InterviewStatus = 'NotStarted' | 'InProgress' | 'Completed' | 'Terminated';

export type ViolationType = 'TabSwitch' | 'WindowBlur' | 'Copy' | 'Paste' | 'MultipleFaces';

export interface TranscriptEntry {
  speaker: string;
  content: string;
  occurredAtUtc: string;
  /** Missing for typed answers. */
  spokenSeconds?: number | null;
  audience: 'Everyone' | 'Recruiters';
}

export interface Evaluation {
  /** `null` if this part was not covered. */
  technicalScore: number | null;
  behavioralScore: number | null;
  compositeScore: number;
  recommendation: string;
}

export type InterviewMode = 'Practice' | 'Exam';

/** What the candidate wants to practice. The names are those of the server. */
export interface InterviewPreferences {
  focus: 'Mixed' | 'Technical' | 'Coding' | 'SystemDesign' | 'Behavioral' | 'RecruiterScreen';
  level: 'Junior' | 'Mid' | 'Senior' | 'Lead';
  style: 'Friendly' | 'Neutral' | 'Challenging';
  length: 'Quick' | 'Full';
  mode: InterviewMode;
}

export interface InterviewConfiguration extends InterviewPreferences {
  durationMinutes: number;
  strikeLimit: number;
}

export type HelpRequest = 'Hint' | 'Clarification' | 'Skip';

/** The agents that talk to the candidate, by the name they have on the server. */
export const INTERVIEWERS: Record<string, { firstName: string; voice: RegExp }> = {
  Moderator: { firstName: 'Sofia', voice: /jenny|samantha|google uk english female|hazel/i },
  'Technical Interviewer': { firstName: 'Maya', voice: /aria|google us english|zira|karen/i },
  'Behavioral Interviewer': { firstName: 'Daniel', voice: /guy|daniel|google uk english male|david/i },
};

export interface Interview {
  sessionId: string;
  candidateName: string;
  jobTitle: string;
  status: InterviewStatus;
  strikeCount: number;
  configuration: InterviewConfiguration;
  startedAtUtc: string | null;
  terminationReason: string | null;
  evaluation: Evaluation | null;
  recruiterView: { candidateCode: string | null; summary: string | null } | null;
}

export interface ActiveInterview {
  sessionId: string;
  candidateName: string;
  jobTitle: string;
  status: InterviewStatus;
  strikeCount: number;
  createdAtUtc: string;
}

export interface InterviewSummary {
  sessionId: string;
  jobTitle: string;
  status: InterviewStatus;
  focus: InterviewPreferences['focus'];
  createdAtUtc: string;
  deletedAfterUtc: string;
  evaluation: Evaluation | null;
}

export interface AnswerReview {
  number: number;
  question: string;
  answer: string;
  score: number;
  feedback: string;
  quote: string | null;
  strongerAnswer: string;
}

export interface Debrief {
  interview: Interview;
  answers: AnswerReview[];
  learningPoints: { kind: 'Strength' | 'Improvement' | 'PracticeTopic'; text: string }[];
  delivery: {
    answers: number;
    averageWordsPerAnswer: number;
    wordsPerMinute: number | null;
    fillerWords: { word: string; count: number }[];
  };
  agentNotes: TranscriptEntry[];
  deletedAfterUtc: string;
}

export const FOCUS_LABELS: Record<InterviewPreferences['focus'], string> = {
  Mixed: 'Technical and behavioral',
  Technical: 'Technical',
  Coding: 'Coding',
  SystemDesign: 'System design',
  Behavioral: 'Behavioral',
  RecruiterScreen: 'Recruiter call',
};
