/** What the candidate can write code in: the name Monaco uses and something to start with. */
export const EDITOR_LANGUAGES = {
  'C#': { id: 'csharp', starter: 'public class Solution\n{\n    // Your code here\n}\n' },
  Java: { id: 'java', starter: 'class Solution {\n    // Your code here\n}\n' },
  Python: { id: 'python', starter: 'def solution():\n    # Your code here\n    pass\n' },
  TypeScript: { id: 'typescript', starter: 'function solution() {\n  // Your code here\n}\n' },
  Go: { id: 'go', starter: 'package main\n\nfunc solution() {\n\t// Your code here\n}\n' },
  SQL: { id: 'sql', starter: '-- Your query here\n' },
} as const;

export type EditorLanguage = keyof typeof EDITOR_LANGUAGES;
