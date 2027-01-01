# AgenticInterview

A mock interview platform in which a team of AI agents interviews a candidate by voice, reviews their code and gives
feedback on every answer. Built with .NET 11, the Microsoft Agent Framework (MAF), SignalR and Angular 22.

**See how it works:** start the application and open `/demo`. It plays a complete interview and shows the agents, the
resume search and the trace while they happen, followed by chapters on design patterns, agentic design, MAF, RAG,
observability, responsible AI, .NET 11, Angular 22 and responsive layout. It needs no API key. The arrow keys move between
chapters, and each one has presenter notes.

## What it offers

- **Interviews that follow the conversation.** Three named interviewers, openly AI, pick up what was said: they ask for an
  example after a vague answer, go deeper after a strong one and help when somebody is stuck.
- **A choice of interview.** Mixed, technical, coding, system design, behavioral or a first call with a recruiter; four
  levels of experience; a friendly, neutral or challenging interviewer; quick or full length.
- **Practice or exam.** Practice is not proctored and shows the notes of all agents afterwards. Exam is proctored.
- **Feedback to learn from.** A score, what worked, what was missing and a stronger version for each answer, with quotes that
  are checked against the transcript. Speaking pace and filler words are counted, not estimated by a model.
- **Progress.** Topics that were difficult come up again in the next interview.
- **Free guides and interview questions** at `/guides` and `/questions`, prerendered for search engines.

Interviews are deleted after 30 days, and users can delete them, or their account, at any time.

## How an interview works

Each interview is one MAF workflow. The candidate is part of it: the workflow halts at a `RequestPort` until they reply,
so nothing is polled and thinking time costs nothing.

```mermaid
flowchart LR
  welcome --> candidate{{candidate}}
  candidate --> router[turn-router]
  router -->|technical phase| technical[technical-interviewer] --> candidate
  router -->|behavioral phase| behavioral[behavioral-interviewer] --> candidate
  router -.->|every answer| observer[hr-observer]
  router -.->|technical answers| facts[fact-checker]
  router -.->|on incidents| proctor
  router -->|closing| farewell --> evaluation
```

`GET /api/agents/workflow` returns this diagram rendered from the workflow that is actually executed.

| Agent | Task | Seen by |
|---|---|---|
| Moderator | Welcomes the candidate and closes the interview | everyone |
| Technical Interviewer | Asks technical questions, adapts the difficulty | everyone |
| Behavioral Interviewer | Asks STAR questions | everyone |
| Code Reviewer | Reviews submitted code (it is never executed) | recruiters |
| Fact Checker | Flags clearly wrong claims, from the model's own knowledge | recruiters |
| HR Observer | Summarizes communication and demeanor | recruiters |
| Proctor | Explains incidents in context | recruiters |
| Evaluator | Scores the interview (structured output) | everyone, at the end |

Design decisions worth knowing:

- **Blackboard.** Agents never call each other. They read from and write to an `InterviewBlackboard`.
- **Agents cannot change anything.** Their only tools are two lookups, bound to the current interview when the agent is
  created. Scores and strikes are written by application code, so a prompt injection has nothing to call.
- **A failing model does not end the interview.** Gemini falls back to Groq; if both fail, questions come from the
  question bank and the evaluation is marked as unavailable.
- **Questions are reviewed before anybody hears them.** `QuestionReview` sends a question back, at most twice, if it repeats an
  earlier one, uses a stock phrase, or asks several things at the same time.
- **Everything can be sent twice.** Starting an interview and every answer carry an ID chosen by the browser, so a retry
  after a lost connection changes nothing.
- **Contact details stay here.** Email addresses, phone numbers and links are removed from a resume before it reaches an AI
  provider, and only the first name is sent.
- **One place for access control.** `SessionAccessBehavior` checks the ownership of every interview request.

## Getting started

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download) and [Node.js 24](https://nodejs.org/). If you do not
want to install the SDK on your machine, `./install-sdk.ps1` (Windows) or `./install-sdk.sh` puts it into `.dotnet` inside
this folder, where `global.json` finds it.

```bash
# Terminal 1: API on http://localhost:8080, with canned AI answers and no API keys
cd src/AgenticInterview.Api
dotnet run --launch-profile offline

# Terminal 2: UI on http://localhost:4200
cd src/AgenticInterview.UI
npm install
npm start
```

To use real models, store the keys outside the repository and start with the `http` profile:

```bash
cd src/AgenticInterview.Api
dotnet user-secrets set "AI:GeminiApiKey" "..."
dotnet user-secrets set "AI:GroqApiKey" "..."    # optional fallback
dotnet run --launch-profile http
```

### Recruiters

The dashboard at `/hr-dashboard` is for recruiters. Register the account, add its address to `Access:RecruiterEmails`,
restart the API and sign in again. The role is only given to accounts that already exist, because email addresses are
not verified.

### Configuration

| Setting | Default | Meaning |
|---|---|---|
| `AI:Mode` | `Online` | `Offline` uses canned answers; refused in production |
| `Interview:TechnicalQuestions`, `Interview:BehavioralQuestions` | 5, 3 | Questions per phase |
| `Interview:MaxConcurrentInterviews` | 100 | Interviews running at once on one instance |
| `RateLimiting:RequestsPerMinute`, `:LoginAttemptsPerMinute`, `:DemosPerMinute` | 200, 10, 10 | Per user or address |
| `Database:Provider` | `Sqlite` | `Postgres` for production |
| `ConnectionStrings:DefaultConnection` | `data/interviews.db` | Accounts, interviews and the keys that protect session cookies |
| `ConnectionStrings:VectorDbConnection` | `data/vectors.db` | Always SQLite; resumes are only indexed while an interview runs |
| `Demo:ThinkingTime` | `00:00:00.700` | Pace of the live demo |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | | Exports traces and metrics, including agents and token usage |

## Tests

```bash
# Backend: unit tests plus integration tests against the real host, SQLite, sqlite-vec and PostgreSQL
# (the first run downloads a portable PostgreSQL; nothing is installed)
dotnet test --solution src/AgenticInterview.slnx

# ... with coverage
dotnet tool restore
dotnet test --solution src/AgenticInterview.slnx --coverlet --results-directory coverage
dotnet reportgenerator "-reports:coverage/**/*.cobertura*.xml" "-targetdir:coverage/report"

# Frontend
cd src/AgenticInterview.UI
npm run check          # lint, formatting, unit tests with coverage, production build

# End to end: a real browser against the real API with the offline model
npx playwright install chromium
npm run e2e            # tests the build in dist, so run it after `npm run check`
```

CI requires 100% line coverage on both sides and fails on any package with a known vulnerability.

## Contributing

[AGENTS.md](AGENTS.md) has the rules of this repository, for people and coding agents. `.github/skills` describes the common
tasks step by step: adding a feature, changing the database, changing the interviewers, writing a guide, updating the demo.

Run this once, so that formatting and lint are checked before every commit:

```bash
git config core.hooksPath .githooks
```

CI runs the same checks again, plus all tests, CodeQL and a review of new packages. They only protect `main` if they are
required: switch on branch protection in the settings of the repository.

## Structure

```
src/
  AgenticInterview.Domain           Aggregates, value objects, domain events
  AgenticInterview.Application      Use cases (MediatR), validation, access control
  AgenticInterview.AgenticSystem    Agents, workflow, guardrails, interview host
  AgenticInterview.Infrastructure   EF Core, AI providers, vector search, PDF, telemetry
  AgenticInterview.Api              REST, SignalR hub, authentication, SPA hosting
  AgenticInterview.UI               Angular application, Playwright tests in e2e/
tests/                              One test project per backend project
```

SQLite and PostgreSQL each have their own migrations. To change the schema, edit the model and run this from the repository
root:

```powershell
$env:AI__Mode = "Offline"
dotnet ef migrations add <Name> --context ApplicationDbContext --project src/AgenticInterview.Infrastructure --startup-project src/AgenticInterview.Api -o Persistence/Migrations

$env:Database__Provider = "Postgres"; $env:ConnectionStrings__DefaultConnection = "Host=localhost"
dotnet ef migrations add <Name> --context PostgresDbContext --project src/AgenticInterview.Infrastructure --startup-project src/AgenticInterview.Api -o Persistence/Migrations/Postgres
```

A test fails if one of them is forgotten. The code excerpts of the demo page are in
`src/AgenticInterview.UI/public/assets/demo/showcase.json`; another test fails when an excerpt no longer matches the source.

## Deployment

The `Dockerfile` builds one image that serves both API and UI; `render.yaml` deploys it to a free Render service. Data is
kept in an external PostgreSQL database, because the disk of a free service is wiped with every deployment:

1. Create a database at any PostgreSQL provider, for example [Neon](https://neon.tech). Render's own free databases expire.
2. Copy its connection string. Both forms work: `postgresql://user:password@host/database?sslmode=require` and
   `Host=...;Database=...;Username=...;Password=...;SSL Mode=Require`.
3. Set it in Render as `ConnectionStrings__DefaultConnection`, next to `AI__GeminiApiKey`. The tables are created at startup.

**Before real people use it:** the free tier of the Gemini API is not meant for personal data, and Google may use what is sent
to it. Resumes are personal data. Enable billing for the key; for users in the EEA, Switzerland and the UK the
[terms](https://ai.google.dev/gemini-api/terms) require it.

The keys that protect session cookies are stored in the database unencrypted, so treat database access like access to every
account.

Running interviews live in the memory of one instance. More than one instance also needs sticky sessions and a SignalR
backplane. A restart ends the interviews that are running; their transcripts are kept.

### Ads

Google AdSense units appear on guides, question pages and other pages with content, never on forms, in the interview room or
on personal pages. The publisher ID is in `ad-banner.component.ts`, `index.html` and `public/ads.txt`. Before you apply:

1. Set the public address in `src/app/shared/seo/site.ts` and `public/robots.txt`, and add the site to Google Search Console with
   `/sitemap.xml`. An own domain is not required, but looks more serious than `onrender.com`.
2. In AdSense, create the consent message under "Privacy & messaging". It is required for visitors from the EEA, the UK and
   Switzerland.
3. Leave Auto ads off, or exclude the tools. Google places those itself, also where ads are not allowed.
4. Make sure that the contact address on the site is read by somebody.

## License

[MIT](LICENSE)
