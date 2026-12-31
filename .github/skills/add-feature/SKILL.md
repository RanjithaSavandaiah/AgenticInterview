---
name: add-feature
description: Add a use case from the database to the user interface. Use when a feature needs a new command, query, endpoint or page.
---

# Add a feature

Work from the inside to the outside, with a test at every step.

1. **Domain.** Put the rule into the aggregate (`src/AgenticInterview.Domain/Entities`). Raise a domain event if others have
   to react. Test it without mocks.
2. **Application.** Add one file in `Features/<Area>` with the request record, its validator and its handler.
   - About one interview: implement `ISessionRequest`. For recruiters: `IRecruiterRequest`.
   - Can the client repeat it? Take an ID from the client and decide with a unique index. Look at `StartInterview.cs`.
   - Return a DTO or a domain value, never an entity.
3. **Infrastructure.** Extend the repository. Project to DTOs with `AsNoTracking` for reading. Limit every list. For a
   schema change, continue with the skill `change-database`.
4. **Api.** The controller only translates HTTP to a request. Add the endpoint to the tests in `AccessTests.cs`.
5. **UI.** Reading: `httpResource`. Writing: a method in a `@Service`. Load the page lazily in `app.routes.ts` with a `title`
   and a `description`, or `noIndex: true` for personal pages. A personal page also belongs into `PERSONAL_PAGES` in
   `app.routes.server.ts` and into `PersonalPages` in `SpaHosting.cs`.
6. Check it on a phone (375 px) and with the keyboard only.
7. Run the commands from `AGENTS.md`. If a demo excerpt no longer matches, use the skill `update-demo`.
