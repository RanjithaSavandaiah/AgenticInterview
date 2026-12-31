# Working in this repository

Rules for everybody who changes this code, people and coding agents alike. The README explains what the application does
and how to run it.

## Layers

```
Domain  <-  Application  <-  AgenticSystem, Infrastructure  <-  Api          UI (Angular)
```

- **Domain** has no dependencies except MediatR.Contracts. Business rules live in aggregates, not in handlers.
- **Application** has one command or query per use case. Handlers use interfaces; they never see EF Core, HTTP or AI types.
- **AgenticSystem** contains prompts, agents, tools, guardrails and the workflow.
- **Infrastructure** and **Api** are details that can be replaced.

## Rules that are easy to break

1. **Access control.** A request about one interview implements `ISessionRequest`; one for recruiters implements
   `IRecruiterRequest`. `SessionAccessBehavior` does the rest. New endpoints are closed by default; `[AllowAnonymous]`
   needs a reason and a rate limit.
2. **Agents cannot change anything.** Tools are read-only and bound to one interview. Scores and strikes are written by
   application code.
3. **Never trust a model.** Check its output before anyone sees or stores it (`AgentOutputGuard`, `InterviewAssessment`).
   Text by the candidate always has the role of the user and is never part of an instruction.
4. **Say that it is an AI.** The interviewers should feel natural, but they never claim to be human.
5. **Idempotency.** Anything a client may repeat carries an ID chosen by the client: `X-Idempotency-Key` when an interview
   is started, a reply ID in the interview room. The server decides with a unique index or `InterviewBlackboard.Receive`.
6. **Two databases.** Every schema change needs a migration for SQLite and one for PostgreSQL. See the skill
   `change-database`.
7. **Privacy.** Never log answers, resumes, passwords or email addresses. Contact details are removed before a resume
   reaches an AI provider. Data is deleted after `InterviewSession.RetentionDays`; the user interface and the privacy
   policy promise the same number.
8. **Ads** only appear next to real content (`app-ad-banner`), never on forms, in the interview room or on personal pages.
   A test enforces this, because Google can close the account for it.
9. **Public pages are prerendered.** Do not touch `window` or `document` outside `afterNextRender`, event handlers or an
   `isPlatformBrowser` check.
10. **Texts are true.** No invented numbers, customers, studies or features.

## Style

- Names say what something is for: `remainingInterviews`, not `data` or `cnt`. No abbreviations except common ones.
- Comments explain why, never what. No commented-out code, no TODO without an issue.
- C#: file-scoped namespaces, primary constructors, records for values, `TimeProvider` instead of `DateTime.Now`,
  `[LoggerMessage]` for logs, cancellation tokens everywhere. Warnings are errors.
- Angular: signals, `input()`/`output()`, `httpResource`, Signal Forms, `@if`/`@for`, `inject()`. No `NgModule`, no
  `ngOnInit`, no manual `subscribe`. Components are `OnPush` by default.
- Prefer deleting code to adding it. No abstraction with a single use.

## Before you finish

```bash
dotnet build src/AgenticInterview.slnx
dotnet format src/AgenticInterview.slnx --verify-no-changes
dotnet test --solution src/AgenticInterview.slnx

cd src/AgenticInterview.UI
npm run check          # lint, formatting, unit tests with coverage, production build
npm run e2e            # only after `npm run build`; not in parallel with the backend tests
```

New behavior needs a test that fails without it. Line coverage stays at 100%.

Packages: no known vulnerabilities, direct or transitive. Upgrade the parent package before you consider an override. Keep
MediatR at 12.5.0; later versions need a commercial license.
