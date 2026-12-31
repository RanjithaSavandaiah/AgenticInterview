---
name: update-demo
description: Keep the demo page at /demo in line with the code. Use when ShowcaseTests fail or a new pattern or framework feature should be shown.
---

# Update the demo

The chapters are in `src/AgenticInterview.UI/public/assets/demo/showcase.json`. Every item quotes lines from a source file.
`ShowcaseTests` fails when these lines are no longer there.

1. Open the file named in the failed test and copy the current lines into `code`, one string per line. Remove the common
   indentation. Lines must follow each other in the source; comparison ignores leading and trailing spaces.
2. Read `text` again. Is it still true? The code changed for a reason.
3. Keep excerpts short: 1 to 12 lines.
4. Name a version in `since` only if you have checked it in the release notes.
5. The scripted interview is in `DemoScript.cs`. The model answers in the order given there, so a new agent call needs a new
   answer.
