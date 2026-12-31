---
name: write-guide
description: Write or update an interview guide or a topic with interview questions. Use for educational content on /guides and /questions.
---

# Write a guide or questions

The content is what visitors, search engines and Google AdSense judge the site by. A thin or generic text does more harm
than no text.

## Guide

1. Create `src/AgenticInterview.UI/src/app/guides/articles/<slug>.ts` (copy the structure of an existing one).
2. Add an entry to `guide-index.ts`. The title has at most 65 characters and the summary 110 to 165.
3. When you change a guide, set `updated`.

## Questions

1. Create or extend `src/app/questions/topics/<slug>.ts` with at least eight questions, each with two or more follow-ups.
2. Add the topic to `topic-index.ts`.

## Quality

- 1,000 words or more, and every section contains something to use today: an example, a sentence to say, code or a table.
- Plain English for readers who are not native speakers. Short sentences. No hype, no filler.
- No invented numbers, studies, quotes or personal stories. Examples are marked as examples.
- Code compiles. Facts are checked against the official documentation.
- Escape `<`, `>` and `&` in HTML, and backticks and `${` in template literals.
- A person who knows the subject reads it before it is published.

`npm run test:coverage` checks length, reading time, links and structure. `npm run build` prerenders the page and adds it to
the sitemap.
