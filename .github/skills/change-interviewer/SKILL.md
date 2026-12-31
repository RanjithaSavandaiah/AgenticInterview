---
name: change-interviewer
description: Change how the AI interviewers talk, follow up or evaluate. Use for prompts, conversation cues, question review and scoring.
---

# Change the interviewer

What makes an interview feel natural is spread over four places. Pick the right one:

| Goal | Place |
|---|---|
| Tone, follow-up strategy, focus, level | `Agents/AgentInstructions.cs` |
| Reaction to the kind of answer (short, unsure, asks for a hint) | `Conversation/ConversationCues.cs` |
| What must never be said (repetition, stock phrases, lists) | `Conversation/QuestionReview.cs` |
| Number of questions and order of phases | `Workflows/InterviewMessages.cs` |

- Prefer code to prompts for everything that can be decided by code. A prompt is a wish, code is a rule.
- Every new rule in `QuestionReview` costs another model call when it is violated. At most three attempts are made.
- Keep "Always end with one question" in the prompt; the offline model recognizes interviewers by it.
- The interviewers say openly that they are AI, and never ask about family, health, age, origin or beliefs.
- Test with `ScriptedChatClient`, then take one real interview with an API key. Read the whole transcript.
